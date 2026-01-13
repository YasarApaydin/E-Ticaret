using Microsoft.AspNetCore.Http;

namespace E_Ticaret.Infrastructure.Abstractions;
public interface IImageUploadService
{

    /// <summary>
    /// Resmi imgbb API’ye yükler ve URL döner.
    /// </summary>
    Task<string> UploadImageAsync(IFormFile file, CancellationToken cancellationToken);

    /// <summary>
    /// Kullanıcı resim yüklemezse default URL döner.
    /// </summary>
    string GetDefaultImageUrl();


}
