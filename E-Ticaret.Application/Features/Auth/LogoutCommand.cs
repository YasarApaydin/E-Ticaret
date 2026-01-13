using E_Ticaret.Domain.Interfaces.Repositories;
using E_Ticaret.Infrastructure.Abstractions;
using GenericRepository;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.Net.Http;
using TS.Result;

namespace E_Ticaret.Application.Features.Auth;
public sealed record LogoutCommand:IRequest<Result<string>>;

internal sealed class LogoutCommandHandler(IHttpContextAccessor httpContextAccessor,
    IRefreshTokenRepository refreshTokenRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<LogoutCommand, Result<string>>
{
    public async Task<Result<string>> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var httpcontext = httpContextAccessor.HttpContext;
        if(httpcontext is null)
        {
            return Result<string>.Failure("HttpContext Bulunamadı.");
        }




        var userIdClaim = httpcontext.User.FindFirst("sub");
        if(userIdClaim is null)
        {
            return Result<string>.Failure("Kullanıcı Kimliği Bulunamadı.");

        }
        var userId = Guid.Parse(userIdClaim.Value);

        await refreshTokenRepository.RevokeUserTokensAsync(userId, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);




   

        httpcontext.Response.Cookies.Delete("refresh_token", new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict
        });

        return Result<string>.Succeed("Çıkış başarıyla yapıldı.");
    }
}
