using E_Ticaret.Domain.Entities;
using E_Ticaret.Domain.Interfaces.Repositories;
using E_Ticaret.Infrastructure.Abstractions;
using FluentValidation;
using GenericRepository;
using Mapster;
using MediatR;
using TS.Result;

namespace E_Ticaret.Application.Features.Cart;

    public sealed record CreateCartCommand(): IRequest<Result<string>>;


internal sealed class CreateCartCommandHandler(ICartRespository cartRespository,ICurrentUserService currentUserService, IUnitOfWork unitOfWork) : IRequestHandler<CreateCartCommand, Result<string>>
{
    public async Task<Result<string>> Handle(CreateCartCommand request, CancellationToken cancellationToken)
    {

        if (!currentUserService.IsAuthenticated || currentUserService.UserId == Guid.Empty)
        {
            return Result<string>.Failure("Yetkisiz erişim veya kullanıcı bulunamadı.");
        }



        bool existingCart = await cartRespository.AnyAsync(c => c.AppUserId == currentUserService.UserId && !c.IsDeleted, cancellationToken);

        if(existingCart)
        {
            return Result<string>.Failure("Kullanıcının Sepeti Zaten Mevcut.");
        }
        var newCart = new E_Ticaret.Domain.Entities.Cart
        {
            AppUserId = currentUserService.UserId
        };
        await cartRespository.AddAsync(newCart,cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);


        return Result<string>.Succeed("Sepet başarıyla oluşturuldu.");
    }
}

