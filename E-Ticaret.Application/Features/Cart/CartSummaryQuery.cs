using E_Ticaret.Domain.Interfaces.Repositories;
using E_Ticaret.Infrastructure.Abstractions;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TS.Result;

namespace E_Ticaret.Application.Features.Cart;
    public sealed record CartSummaryQuery():IRequest<Result<CartSummaryResponse>>;



public sealed class CartSummaryResponse
{
    public Guid UserId { get; set; }
    public int TotalItemCount { get; set; }
    public int ProductCount { get; set; }
    public decimal TotalPrice { get; set; }
}

internal sealed class CartSummaryQueryHandler(ICartRespository cartRespository, ICurrentUserService currentUserService) : IRequestHandler<CartSummaryQuery, Result<CartSummaryResponse>>
{
    public async Task<Result<CartSummaryResponse>> Handle(CartSummaryQuery request, CancellationToken cancellationToken)
    {
        if (!currentUserService.IsAuthenticated || currentUserService.UserId == Guid.Empty)
        {
            return Result<CartSummaryResponse>.Failure("Yetkisiz Erişim.");
        }



        var cartSummary = await cartRespository.Where(c => c.AppUserId == currentUserService.UserId).Include(c => c.Items).ThenInclude(i => i.Product).FirstOrDefaultAsync(cancellationToken);
    
    if(cartSummary is null)
        {
            return Result<CartSummaryResponse>.Failure("Sepet bulunamadı.");
        }



        var response = new CartSummaryResponse
        {
            UserId = currentUserService.UserId,
            ProductCount = cartSummary.Items.Count,
            TotalItemCount = cartSummary.Items.Sum(i => (int)i.Quantity),
            TotalPrice = cartSummary.Items.Sum(i => i.Quantity * i.UnitPrice)
        };
        return Result<CartSummaryResponse>.Succeed(response);

    }
}


