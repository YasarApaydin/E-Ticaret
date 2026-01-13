using Microsoft.Extensions.Options;
using System.Runtime;
using Iyzipay;
namespace E_Ticaret.Infrastructure.Options;
public sealed class IyzicoOptionsFactory
{

    private readonly IOptions<IyzicoSettings> _settings;
    public IyzicoOptionsFactory(IOptions<IyzicoSettings> settings)
    {
        _settings = settings;
    }
    public Iyzipay.Options Create()
    {
        return new Iyzipay.Options
        {
            ApiKey = _settings.Value.ApiKey,
            SecretKey = _settings.Value.SecretKey,
            BaseUrl = _settings.Value.BaseUrl
      
        };
    }
}
