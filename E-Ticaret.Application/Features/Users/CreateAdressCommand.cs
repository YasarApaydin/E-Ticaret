using E_Ticaret.Domain.Entities;
using E_Ticaret.Domain.Interfaces.Repositories;
using E_Ticaret.Infrastructure.Abstractions;
using FluentValidation;
using GenericRepository;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Identity;
using TS.Result;

namespace E_Ticaret.Application.Features.Users;
public sealed record CreateAdressCommand( string AddressLine1,string Addressheader, string? AddressLine2, string City, string PostalCode, string Country):IRequest<Result<string>>;



internal sealed class CreateAdressCommandHandler(UserManager<AppUser> userManager, ICurrentUserService currentUserService, IAddressRepository addressRepository,IUnitOfWork unitOfWork) : IRequestHandler<CreateAdressCommand, Result<string>>
{
    public async Task<Result<string>> Handle(CreateAdressCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(currentUserService.UserId.ToString());
        if(user is null)
        {
            return Result<string>.Failure("User Not Found");

        }

        var ischeck = await addressRepository.AnyAsync(p => p.UserId== currentUserService.UserId  && p.Addressheader.ToLower() == request.Addressheader.ToLower() && !p.IsDeleted, cancellationToken);
        if (ischeck)
        {
            return Result<string>.Failure("Bu Adres Başlığı Zaten Mevcut");
        }

        UserAddress address = request.Adapt<UserAddress>();
        address.UserId = currentUserService.UserId;
        addressRepository.Add(address);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<string>.Succeed("Address Başarıyla Eklendi.");


    }
}



public sealed class CreateAdressCommandValidator:AbstractValidator<CreateAdressCommand>
{
    public CreateAdressCommandValidator()
    {
       
        RuleFor(x => x.Addressheader).NotNull().NotEmpty().WithMessage("Adres Başlığı Boş Olamaz.");
        RuleFor(x => x.Addressheader).MinimumLength(2).WithMessage("Adres Başlığı En Az 2 Karakter Olmalıdır.");
        RuleFor(x => x.AddressLine1).NotNull().NotEmpty().WithMessage("Adres Satırı Boş Olamaz.");
        RuleFor(x => x.AddressLine1).MinimumLength(3).WithMessage("Adres Satırı En Az 3 Karakter olmalıdır.");
        RuleFor(x => x.City).NotNull().NotEmpty().WithMessage("Şehir Boş Olamaz.");
        RuleFor(x => x.City).MinimumLength(3).WithMessage("Şehir En Az 3 Karakter Olmalıdır.");
        RuleFor(x => x.PostalCode).NotNull().NotEmpty().WithMessage("Posta Kodu Boş Olamaz.");
        RuleFor(x => x.Country).NotNull().NotEmpty().WithMessage("Ülke Boş Olamaz.");
        RuleFor(x => x.Country).MinimumLength(3).WithMessage("Ülke En Az 3 Karekter Olmalıdır.");
    }

}