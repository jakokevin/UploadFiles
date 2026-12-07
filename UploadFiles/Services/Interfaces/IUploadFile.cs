namespace UploadFiles.Services.Interfaces
{
    public interface IUploadFile
    {
        Task<object> UploadAsync(IFormFile formFile);
        Task<object> DownloadAsync(Guid id);
    }
}
