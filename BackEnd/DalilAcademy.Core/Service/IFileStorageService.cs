namespace SafeDrive.Core.Service
{
    public interface IFileStorageService
    {
        void DeleteImage(string photoUrl);

        Task<string> SaveImageAsync(
            Stream stream,
            string fileName,
            string contentType,
            long fileLength,
            string folder);
    }
}

