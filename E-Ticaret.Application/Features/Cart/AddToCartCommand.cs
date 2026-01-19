using E_Ticaret.Domain.Entities;
using E_Ticaret.Domain.Interfaces.Repositories;
using E_Ticaret.Infrastructure.Abstractions;
using FluentValidation;
using GenericRepository;
using MediatR;
using TS.Result;

namespace E_Ticaret.Application.Features.Cart;

    public sealed record AddToCartCommand(
    Guid ProductId,
    int Quantity) :IRequest<Result<string>>;


internal sealed class AddToCartCommandHandler(
        ICartRespository cartRepository,
    IProductRepository productRepository,
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService
    ) : IRequestHandler<AddToCartCommand, Result<string>>
{
    public async Task<Result<string>> Handle(AddToCartCommand request, CancellationToken cancellationToken)
    {

        var userId = currentUserService.UserId;
        if (userId == Guid.Empty)
        {
            return Result<string>.Failure("Kullanıcı bulunamadı.");

        }
            




        var product = await productRepository.GetByExpressionAsync(x => x.Id == request.ProductId, cancellationToken);
        if (product is null)
        {
            return Result<string>.Failure("Ürün Bulunamadı.");
        }


        var cart = await cartRepository.GetCartWithItemsAsync(userId, cancellationToken);

        var existingQuantity = cart?.Items
            .FirstOrDefault(x => x.ProductId == request.ProductId)
            ?.Quantity ?? 0;

        if (existingQuantity + request.Quantity > product.Stoct)
            return Result<string>.Failure("Stok yetersiz.");





        if (cart is null)
        {
             cart = new E_Ticaret.Domain.Entities.Cart
            {
                
                 AppUserId = userId,
                 Items = new List<CartItem>()
             };


           await cartRepository.AddAsync(cart,cancellationToken);
        }


        var cartItem = cart.Items.FirstOrDefault(x => x.ProductId == request.ProductId);

        if (cartItem is null)
        {
            cart.Items.Add(new CartItem   
            {
                ProductId = request.ProductId,
                Quantity = request.Quantity,
                UnitPrice = product.Price
            });
        }
        else
        {
            cartItem.Quantity += request.Quantity;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<string>.Succeed($"{product.Name} sepete eklendi.");

    }
}


public sealed class AddToCartCommandValidator : AbstractValidator<AddToCartCommand>
{
    public AddToCartCommandValidator()
    {
     

        RuleFor(x => x.ProductId)
            .NotEmpty().NotNull().WithMessage("Ürün ID boş olamaz.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("Adet 0'dan büyük olmalıdır.");
    }
}
