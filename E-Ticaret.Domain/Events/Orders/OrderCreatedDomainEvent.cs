using MediatR;

namespace E_Ticaret.Domain.Events.Orders;
public sealed record OrderCreatedDomainEvent(Guid OrderId):INotification;
