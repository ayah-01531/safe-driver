using SafeDrive.Core.Service;

namespace SafeDrive.Infra.Service
{
    public class FileStorageService : IFileStorageService
    {
        private readonly string root;

        public FileStorageService(string webRootPath)
        {
            root = webRootPath;
        }

        public void DeleteImage(string photoUrl)
        {
            if (string.IsNullOrWhiteSpace(photoUrl))
                return;

            var parts = photoUrl.Split('/');

            if (parts.Length != 4 ||
                parts[0] != "" ||
                parts[1] != "uploads" ||
                string.IsNullOrWhiteSpace(parts[2]) ||
                string.IsNullOrWhiteSpace(parts[3]) ||
                parts[2] is "." or ".." ||
                parts[3] is "." or ".." ||
                Path.GetFileName(parts[2]) != parts[2] ||
                Path.GetFileName(parts[3]) != parts[3] ||
                parts[2].Contains('\\') ||
                parts[3].Contains('\\'))
                throw new ArgumentException("Invalid image URL.");

            var path = Path.Combine(root, "uploads", parts[2], parts[3]);

            if (File.Exists(path))
                File.Delete(path);
        }
        public async Task<string> SaveImageAsync(
            Stream stream, string fileName, string contentType,
            long fileLength, string folder)
        {
            const long maxSize = 2 * 1024 * 1024;

            var types = new Dictionary<string, string>
            {
                [".jpg"] = "image/jpeg",
                [".jpeg"] = "image/jpeg",
                [".png"] = "image/png",
                [".webp"] = "image/webp"
            };

            var ext = Path.GetExtension(fileName).ToLowerInvariant();

            if (fileLength <= 0 || fileLength > maxSize ||
                !types.TryGetValue(ext, out var expected) ||
                !string.Equals(contentType, expected, StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Invalid image type or size (maximum 2 MB).");

            var header = new byte[12];
            await stream.ReadExactlyAsync(header);

            bool valid = ext switch
            {
                ".jpg" or ".jpeg" => header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
                ".png" => header.AsSpan(0, 8).SequenceEqual(
                    new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }),
                ".webp" => header.AsSpan(0, 4).SequenceEqual("RIFF"u8) &&
                           header.AsSpan(8, 4).SequenceEqual("WEBP"u8),
                _ => false
            };

            if (!valid)
                throw new ArgumentException("Image content does not match its type.");

            if (string.IsNullOrWhiteSpace(folder) ||
                folder != Path.GetFileName(folder) ||
                folder is "." or "..")
                throw new ArgumentException("Invalid upload folder.");

            var directory = Path.Combine(root, "uploads", folder);
            Directory.CreateDirectory(directory);

            var name = $"{Guid.NewGuid():N}{ext}";
            var path = Path.Combine(directory, name);

            try
            {
                await using var output = new FileStream(path, FileMode.CreateNew);
                await output.WriteAsync(header);
                var buffer = new byte[81920];
long totalBytes = header.Length;
int bytesRead;

while ((bytesRead = await stream.ReadAsync(buffer)) > 0)
{
    totalBytes += bytesRead;

    if (totalBytes > maxSize)
        throw new ArgumentException("Image exceeds the maximum size of 2 MB.");

    await output.WriteAsync(buffer.AsMemory(0, bytesRead));
}

if (totalBytes != fileLength)
    throw new ArgumentException("Image size does not match the uploaded file.");
            }
            catch
            {
                if (File.Exists(path)) File.Delete(path);
                throw;
            }

            return $"/uploads/{folder}/{name}";
        }
    }
}


