namespace E_Ticaret.Infrastructure.Options;
public sealed class IyzicoSettings
{
    public string ApiKey { get; set; } = default!;
    public string SecretKey { get; set; } = default!;
    public string BaseUrl { get; set; } = default!;
    public string CallbackUrl { get; set; } = default!;
}
