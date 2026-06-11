using Microsoft.AspNetCore.Http;
namespace CleanArchitecture.Application.Abstractions.Services;

public interface IFileStorageService
{
    Task<string> SaveFileAsync(
        IFormFile file,
        string folder,
        CancellationToken cancellationToken = default);

    void DeleteFile(string fileName, string folder);
}