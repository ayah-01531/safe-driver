namespace SafeDrive.Core.Storage
{
   public interface IImageService
    {
        Task<string> SaveVehicleImageAsync(Stream content, string fileName, long length);
        void DeleteVehicleImage(string? imageUrl);
    }
}
