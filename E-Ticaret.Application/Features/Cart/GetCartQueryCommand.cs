using E_Ticaret.Domain.Dtos;
using E_Ticaret.Domain.Interfaces.Repositories;
using E_Ticaret.Infrastructure.Abstractions;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TS.Result;

namespace E_Ticaret.Application.Features.Cart;
    public sealed record GetCartQueryCommand(): IRequest<Result<GetCartQueryResponse>>;



public sealed class  GetCartQueryResponse  :EntityDto
{

    public Guid UserId { get; set; }
    public decimal TotalPrice { get; set; }
    public List<CartItemResponse> Items { get; set; } = new();
}


public sealed class CartItemResponse
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal => Quantity * UnitPrice;
    public string ImageUrl { get; set; } = string.Empty;
}

internal sealed class GetCartQueryCommandHandler(ICartRespository cartRespository,ICurrentUserService currentUserService) : IRequestHandler<GetCartQueryCommand, Result<GetCartQueryResponse>>
{
    public async Task<Result<GetCartQueryResponse>> Handle(GetCartQueryCommand request, CancellationToken cancellationToken)
    {

        if (!currentUserService.IsAuthenticated)
        {
            return Result<GetCartQueryResponse>.Failure("Yetkisiz Erişim.");
        }


        var cartQuery = cartRespository.Where(c => c.AppUserId == currentUserService.UserId).Include(x => x.Items).ThenInclude(p => p.Product).Select(cart => new GetCartQueryResponse
        {

            Id = cart.Id,
            UserId = cart.AppUserId,
            Items = cart.Items.Select(item => new CartItemResponse
            {
                ProductId = item.ProductId,
                ProductName = item.Product.Name,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                ImageUrl = item.Product.ImageUrl,
            }).ToList()

        });

        var cart = await cartQuery.FirstOrDefaultAsync(cancellationToken);
        if(cart is null)
        {
            return Result<GetCartQueryResponse>.Failure("Sepet bulunamadı.");
        }
        cart.TotalPrice = cart.Items.Sum(i => i.LineTotal);

        return new Result<GetCartQueryResponse>(cart);
    }
}

