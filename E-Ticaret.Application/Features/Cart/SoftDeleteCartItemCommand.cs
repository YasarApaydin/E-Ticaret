using E_Ticaret.Domain.Interfaces.Repositories;
using E_Ticaret.Infrastructure.Abstractions;
using FluentValidation;
using GenericRepository;
using MediatR;
using TS.Result;

namespace E_Ticaret.Application.Features.Cart;
    public sealed record SoftDeleteCartItemCommand( Guid ProductId) :IRequest<Result<string>>;

internal sealed class SoftDeleteCartItemCommandHandler(ICartRespository cartRespository, IUnitOfWork unitOfWork,ICurrentUserService currentUserService) : IRequestHandler<SoftDeleteCartItemCommand, Result<string>>
{
    public async Task<Result<string>> Handle(SoftDeleteCartItemCommand request, CancellationToken cancellationToken)
    {
        if (!currentUserService.IsAuthenticated)
        {
            return Result<string>.Failure("Yetkisiz erişim.");
        }



        var cart = await cartRespository.GetCartWithItemsAsync(currentUserService.UserId, cancellationToken);

        if (cart is null)
        {
            return Result<string>.Failure("Kullanıcının sepeti bulunamadı.");
        }


        var cartItem = cart.Items.FirstOrDefault(x => x.ProductId == request.ProductId);
        if(cartItem is null)
        {
            return Result<string>.Failure("Bu Ürün Sepetde Bulunmuyor.");
        }

        cartItem.IsDeleted = true;
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<string>.Succeed("Ürün Sepetden Başarıyla Kaldırıldı.");

    }
}
public sealed class SoftDeleteCartItemCommandValidator : AbstractValidator<SoftDeleteCartItemCommand>
{
    public SoftDeleteCartItemCommandValidator()
    {
       
        RuleFor(x => x.ProductId).NotEmpty().NotNull().WithMessage("ProductId Boş Olamaz!");
    }
}