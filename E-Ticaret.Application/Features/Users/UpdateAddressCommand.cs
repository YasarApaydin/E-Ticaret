using E_Ticaret.Domain.Entities;
using E_Ticaret.Domain.Interfaces.Repositories;
using FluentValidation;
using GenericRepository;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Identity;
using TS.Result;

namespace E_Ticaret.Application.Features.Users;
public sealed record UpdateAddressCommand(Guid Id, Guid UserId, string? AddressLine1, string? Addressheader, string? AddressLine2, string? City, string? PostalCode, string? Country) :IRequest<Result<string>>;



internal sealed class UdateAddressCommandHandler(UserManager<AppUser> userManager, IAddressRepository addressRepository, IUnitOfWork unitOfWork) : IRequestHandler<UpdateAddressCommand, Result<string>>
{
    public async Task<Result<string>> Handle(UpdateAddressCommand request, CancellationToken cancellationToken)
    {

        UserAddress adressIsCheck = await addressRepository.GetByExpressionAsync(p => p.Id == request.Id, cancellationToken);
        if(adressIsCheck is null)
        {
            return Result<string>.Failure("Address Not Found.");
        }


        var user = await userManager.FindByIdAsync(request.UserId.ToString());
        if (user is null)
        {
            return Result<string>.Failure("User Not Found");

        }

        var ischeck = await addressRepository.AnyAsync(p => p.UserId == request.UserId && p.Addressheader == request.Addressheader, cancellationToken);
        if (ischeck)
        {
            return Result<string>.Failure("Bu Adres Başlığı Zaten Mevcut");
        }

        request.Adapt(adressIsCheck);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<string>.Succeed("Adresiniz Başarılı Bir Şekilde Güncellendi.");


    }
}



public sealed class UpdateAddressCommandValidator : AbstractValidator<UpdateAddressCommand>
{
    public UpdateAddressCommandValidator()
    {
        RuleFor(x => x.Id).NotNull().NotEmpty().WithMessage("Adres Id Boş Olamaz.");
        RuleFor(x => x.UserId).NotNull().NotEmpty().WithMessage("Kullanıcı Id Boş Olamaz.");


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