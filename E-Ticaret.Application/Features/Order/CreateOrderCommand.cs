using E_Ticaret.Domain.Entities;
using E_Ticaret.Domain.Enums;
using E_Ticaret.Domain.Events.Orders;
using E_Ticaret.Domain.Interfaces.Repositories;
using E_Ticaret.Infrastructure.Abstractions;
using FluentValidation;
using GenericRepository;
using MediatR;
using Microsoft.AspNetCore.Components.Forms;
using TS.Result;

namespace E_Ticaret.Application.Features.Order;
    public sealed record CreateOrderCommand(): IRequest<Result<Guid>>;



internal sealed class CreateOrderCommandHandler(ICartRespository cartRepository,
    IOrderRepository orderRepository,
    IUnitOfWork unitOfWork,IMediator mediator, ICurrentUserService currentUserService) : IRequestHandler<CreateOrderCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {

        if (!currentUserService.IsAuthenticated || currentUserService.UserId == Guid.Empty)
        {

            return Result<Guid>.Failure("Yetkisiz erişim veya kullanıcı bulunamadı.");
        }

        var cart = await cartRepository.GetCartWithItemsAsync(currentUserService.UserId,cancellationToken);
    if(cart is null || !cart.Items.Any())
        {
            return Result<Guid>.Failure("Sepet Boş");
        }


        var order = new E_Ticaret.Domain.Entities.Order
        {
            UserId = currentUserService.UserId,
            Status = OrderStatus.Pending,
            TotalPrice = cart.Items.Sum(x=> x.UnitPrice* x.Quantity)
        };



        foreach(var item in cart.Items) {

            order.Items.Add(new OrderItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            });
        }


        await orderRepository.AddAsync(order);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await mediator.Publish(
    new OrderCreatedDomainEvent(order.Id),
    cancellationToken);

        return Result<Guid>.Succeed(order.Id);

    
    }
}


