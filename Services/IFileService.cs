namespace ValousWorld.Web.Services;

public interface IFileService
{
    Task<string> SaveImageAsync(IFormFile file, string folder);
    void DeleteImage(string? relativeUrl);
    Task<string> SaveVideoAsync(IFormFile file, string folder);
    void DeleteVideo(string? relativeUrl);
}