using E_Ticaret.Domain.Entities;
using E_Ticaret.Infrastructure.Abstractions;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Identity;
using TS.Result;

namespace E_Ticaret.Application.Features.Users;
    public sealed record PassiveUserCommand():IRequest<Result<string>>;



internal sealed class PassiveUserCommandHandler(UserManager<AppUser> userManager,ICurrentUserService currentUserService) : IRequestHandler<PassiveUserCommand, Result<string>>
{
    public async Task<Result<string>> Handle(PassiveUserCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(currentUserService.UserId.ToString());
    
    
    if(user is null)
        {
            return Result<string>.Failure("Kullanıcı Bulunamadı.");
        }


        if (user.LockoutEnd == DateTimeOffset.MaxValue)
        {
            return Result<string>.Failure("Kullanıcı zaten pasif durumda.");
        }


        user.LockoutEnabled = true;
        user.LockoutEnd = DateTimeOffset.MaxValue;

        var updateResult = await userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            return Result<string>.Failure(string.Join(", ", updateResult.Errors.Select(e => e.Description)));
        }


        return Result<string>.Succeed("Hesap Pasif Edilmiştir.");


    
    }
}


