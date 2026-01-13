using E_Ticaret.Domain.Events.Orders;
using E_Ticaret.Domain.Interfaces.Repositories;
using GenericRepository;
using MediatR;
using TS.Result;

namespace E_Ticaret.Application.EventHandlers.Orders;
internal sealed class DecreaseStockOnOrderCreatedHandler(IOrderRepository orderRepository, IProductRepository productRepository, IUnitOfWork unitOfWork) : INotificationHandler<OrderCreatedDomainEvent>
{
    public async Task Handle(OrderCreatedDomainEvent notification, CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetByExpressionWithTrackingAsync(x => x.Id == notification.OrderId, cancellationToken);

        if(order is null)
        {
            return;

        }



        foreach(var item in order.Items)
        {
            var product = await productRepository.GetByExpressionWithTrackingAsync(x => x.Id == item.ProductId, cancellationToken);

            if(product is null)
            {
                continue;
            }


            product.Stoct -=  item.Quantity;
            productRepository.Update(product);
        }
        await unitOfWork.SaveChangesAsync(cancellationToken);

    }
}
