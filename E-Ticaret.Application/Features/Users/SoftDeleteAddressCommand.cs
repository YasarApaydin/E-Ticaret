using E_Ticaret.Domain.Entities;
using E_Ticaret.Domain.Interfaces.Repositories;
using FluentValidation;
using GenericRepository;
using MediatR;
using Microsoft.AspNetCore.Identity;
using TS.Result;

namespace E_Ticaret.Application.Features.Users;
public sealed record SoftDeleteAddressCommand(Guid UserId,Guid AddressId):IRequest<Result<string>>;

internal sealed class SoftDeleteAddressCommandHandler(IAddressRepository addressRepository, IUnitOfWork unitOfWork, UserManager<AppUser> userManager) : IRequestHandler<SoftDeleteAddressCommand, Result<string>>
{
    public async Task<Result<string>> Handle(SoftDeleteAddressCommand request, CancellationToken cancellationToken)
    {
        // Kullanıcı var mı?
        var user = await userManager.FindByIdAsync(request.UserId.ToString());
        if (user is null)
        {

            return Result<string>.Failure("User not found");
        }

        // Adres kullanıcıya mı ait?
        var address = await addressRepository
            .GetByExpressionWithTrackingAsync(
                x => x.Id == request.AddressId &&
                     x.UserId == request.UserId &&
                     !x.IsDeleted,
                cancellationToken);

        if (address is null)
            return Result<string>.Failure("Address not found");

        // Soft delete
        address.IsDeleted = true;
    

        addressRepository.Update(address);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return Result<string>.Succeed("Address başarıyla silindi");
    }
}
    


public sealed class SoftDeleteAddressValidator : AbstractValidator<SoftDeleteAddressCommand>
{
    public SoftDeleteAddressValidator()
    {
        RuleFor(x => x.AddressId).NotEmpty().NotNull().WithMessage("Address Bulunamadı.");
        RuleFor(x => x.UserId).NotNull().NotEmpty().WithMessage("Kullanıcı Bulunamadı.");
    }
}