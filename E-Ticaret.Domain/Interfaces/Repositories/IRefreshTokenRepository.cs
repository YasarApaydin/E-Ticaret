using E_Ticaret.Domain.Entities;
using GenericRepository;

namespace E_Ticaret.Domain.Interfaces.Repositories;
public interface IRefreshTokenRepository:IRepository<RefreshToken>
{

   
    Task<RefreshToken?> GetByHashAsync(string tokenHash, CancellationToken cancellationToken = default);
    Task RevokeUserTokensAsync(Guid userId, CancellationToken cancellationToken = default);

}
