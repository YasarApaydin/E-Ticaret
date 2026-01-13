using E_Ticaret.Infrastructure.Abstractions;
using E_Ticaret.Infrastructure.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace E_Ticaret.Persistence.Services;
internal sealed class ImageService : IImageUploadService
{


    private readonly HttpClient httpClient;
    private readonly string apiKey;

    private const string DEFAULT_IMAGE_URL = "https://i.ibb.co/C5361p8K/default.jpg";
    public ImageService(IOptions<ImgbbOptions> options, HttpClient httpClient)
    {
        this.apiKey = options.Value.ApiKey;
        this.httpClient = httpClient;
    }


    public string GetDefaultImageUrl()
    {
        return DEFAULT_IMAGE_URL;
    }

    public async Task<string> UploadImageAsync(IFormFile file, CancellationToken cancellationToken)
    {
        if(file==null || file.Length == 0)
        {
            return DEFAULT_IMAGE_URL;
        }
        using var ms = new MemoryStream();
        await file.CopyToAsync(ms, cancellationToken);
        var bytes = ms.ToArray();
        string base64Image = Convert.ToBase64String(bytes);


        using var context = new MultipartFormDataContent();
        context.Add(new StringContent(base64Image), "image");
        string url = $"https://api.imgbb.com/1/upload?key={apiKey}";
        var response = await httpClient.PostAsync(url, context, cancellationToken);
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync(cancellationToken);


        using var doc = JsonDocument.Parse(json);
        string imageUrl = doc.RootElement.GetProperty("data").GetProperty("url").GetString();

        return imageUrl;
    }
}
