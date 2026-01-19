using E_Ticaret.Domain.Entities;
using E_Ticaret.Domain.Interfaces.Repositories;
using E_Ticaret.Infrastructure.Abstractions;
using FluentValidation;
using GenericRepository;
using MediatR;
using Microsoft.AspNetCore.Identity;
using TS.Result;

namespace E_Ticaret.Application.Features.Users;
public sealed record SoftDeleteAddressCommand(Guid AddressId):IRequest<Result<string>>;

internal sealed class SoftDeleteAddressCommandHandler(IAddressRepository addressRepository,ICurrentUserService currentUserService, IUnitOfWork unitOfWork, UserManager<AppUser> userManager) : IRequestHandler<SoftDeleteAddressCommand, Result<string>>
{
    public async Task<Result<string>> Handle(SoftDeleteAddressCommand request, CancellationToken cancellationToken)
    {
       
        var user = await userManager.FindByIdAsync(currentUserService.UserId.ToString());
        if (user is null)
        {

            return Result<string>.Failure("User not found");
        }


        var address = await addressRepository
            .GetByExpressionWithTrackingAsync(
                x => x.Id == request.AddressId &&
                     x.UserId == currentUserService.UserId &&
                     !x.IsDeleted,
                cancellationToken);

        if (address is null)
            return Result<string>.Failure("Address not found");

    
        address.IsDeleted = true;
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return Result<string>.Succeed("Address başarıyla silindi.");
    }
}
    


public sealed class SoftDeleteAddressValidator : AbstractValidator<SoftDeleteAddressCommand>
{
    public SoftDeleteAddressValidator()
    {
        RuleFor(x => x.AddressId).NotEmpty().NotNull().WithMessage("Address Bulunamadı.");

    }
}