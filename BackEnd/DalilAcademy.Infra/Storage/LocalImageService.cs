using SafeDrive.Core.Exceptions;
using SafeDrive.Core.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Infra.Storage
{
   public class LocalImageService() : IImageService
    {
        private readonly string _folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "vehicles");
        private static readonly string[] Allowed = [".jpg", ".jpeg", ".png", ".webp"];
        public void DeleteVehicleImage(string? imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl)) return;
            var path = Path.Combine(_folder, Path.GetFileName(imageUrl));
            if (File.Exists(path))
                File.Delete(path);
        }

        public async Task<string> SaveVehicleImageAsync(Stream content, string fileName, long length)
        {
            if (length == 0 || length > 2 * 1024 * 1024)
                throw new InvalidFileException("Image must be les than 2MB");
            var ext = Path.GetExtension(fileName).ToLower();
            if (!Allowed.Contains(ext))
                throw new InvalidFileException("Only,.jpg, .jpeg, .png, .webp images are allowed.");
            Directory.CreateDirectory(_folder);
            var name = $"{Guid.NewGuid()} {ext}";
            await using var file = File.Create(Path.Combine(_folder, name));
            await content.CopyToAsync(file);
            return "/images/vehicle/" + name;
        }
    }
}
