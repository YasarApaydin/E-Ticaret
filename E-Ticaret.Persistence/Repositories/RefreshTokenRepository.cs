using E_Ticaret.Domain.Entities;
using E_Ticaret.Domain.Interfaces.Repositories;
using E_Ticaret.Persistence.Context;
using GenericRepository;
using Microsoft.EntityFrameworkCore;

namespace E_Ticaret.Persistence.Repositories;
internal sealed class RefreshTokenRepository : Repository<RefreshToken, AppDbContext>, IRefreshTokenRepository
{

    private readonly AppDbContext appDbContext;
    public RefreshTokenRepository(AppDbContext context) : base(context)
    {
        appDbContext = context;
    }

    public async Task<RefreshToken> GetByHashAsync(string tokenHash, CancellationToken cancellationToken = default)
    {
        return await appDbContext.Set<RefreshToken>()
           .FirstOrDefaultAsync(x => x.TokenHash == tokenHash, cancellationToken);
    }

    public async Task RevokeUserTokensAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var tokens = await appDbContext.Set<RefreshToken>()
            .Where(x => x.UserId == userId && !x.IsRevoked)
            .ToListAsync(cancellationToken);

        foreach (var token in tokens)
        {
            token.IsRevoked = true;
        }
    }
}
