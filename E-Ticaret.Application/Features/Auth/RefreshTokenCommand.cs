using E_Ticaret.Domain.Entities;
using E_Ticaret.Domain.Interfaces.Repositories;
using E_Ticaret.Infrastructure.Abstractions;
using GenericRepository;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using TS.Result;

namespace E_Ticaret.Application.Features.Auth;
public sealed record RefreshTokenCommand():IRequest<Result<string>>;

internal sealed class RefreshTokenCommandHandler(IJwtProvider jwtProvider, UserManager<AppUser> userManager, IRefreshTokenRepository refreshTokenRepository, IHttpContextAccessor httpContextAccessor,IUnitOfWork unitOfWork) : IRequestHandler<RefreshTokenCommand, Result<string>>
{
    public async Task<Result<string>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var refreshToken = httpContextAccessor.HttpContext!.Request.Cookies["refresh_token"];
    
    if(refreshToken is null)
        {
            return Result<string>.Failure("Refresh Token Bulunamadı.");
        }

        string refreshHash = jwtProvider.HashRefreshToken(refreshToken);
        var storedToken = await refreshTokenRepository.GetByHashAsync(refreshHash, cancellationToken);

        if(storedToken is null || storedToken.IsRevoked || storedToken.Expires < DateTimeOffset.UtcNow)
        {
            return Result<string>.Failure("Gecersiz Token.");
        }

        if (storedToken.ReplacedByTokenHash is not null)
        {
            await refreshTokenRepository.RevokeUserTokensAsync(storedToken.UserId, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<string>.Failure("Token reuse tespit edildi. Güvenlik nedeniyle çıkış yapıldı.");
        }


       


        var user = await userManager.FindByIdAsync(storedToken.UserId.ToString());

        if(user is null)
        {
            return Result<string>.Failure("Kullanıcı Bulunamadı.");

        }




        var role = (await userManager.GetRolesAsync(user)).First();


        string newaccessToken =await jwtProvider.CreateTokenAsync(user, role, cancellationToken);


        string newRefreshToken = await jwtProvider.CreateRefreshTokenAsync();
        string newHash = jwtProvider.HashRefreshToken(newRefreshToken);
        storedToken.IsRevoked = true;
        storedToken.ReplacedByTokenHash = newHash;

        await refreshTokenRepository.AddAsync(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = newHash,
            Expires = DateTimeOffset.UtcNow.AddDays(7)

        },cancellationToken);


        await unitOfWork.SaveChangesAsync(cancellationToken);
        httpContextAccessor.HttpContext.Response.Cookies.Append(
        "refresh_token",
        newRefreshToken,
        new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTimeOffset.UtcNow.AddDays(7)
        });


        return Result<string>.Succeed(newaccessToken);
    }
}
