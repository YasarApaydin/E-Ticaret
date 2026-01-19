using E_Ticaret.Domain.Interfaces.Repositories;
using E_Ticaret.Infrastructure.Abstractions;
using FluentValidation;
using GenericRepository;
using MediatR;
using TS.Result;

namespace E_Ticaret.Application.Features.Cart;
    public sealed record ClearCartCommand():IRequest<Result<string>>;


internal sealed class ClearCartCommandHandler(ICartRespository cartRespository,IUnitOfWork unitOfWork,ICurrentUserService currentUserService) : IRequestHandler<ClearCartCommand, Result<string>>
{
    public async Task<Result<string>> Handle(ClearCartCommand request, CancellationToken cancellationToken)
    {

        if (!currentUserService.IsAuthenticated || currentUserService.UserId==Guid.Empty)
        {
            return Result<string>.Failure("Yetkisiz erişim veya kullanıcı bulunamadı.");
        }

        var cart = await cartRespository.GetCartWithItemsAsync(currentUserService.UserId, cancellationToken);

        if(cart is null)
        {
            return Result<string>.Failure("Kullanıcı Sepeti Bulunamadı.");
        }

        if (!cart.Items.Any())
        {
            return Result<string>.Failure("Sepet Zaten Boş");
        }

        cart.Items.Clear();
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<string>.Succeed("Sepet Başarıyla Temizlendi.");



    }
}


