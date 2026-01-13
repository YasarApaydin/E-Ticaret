using E_Ticaret.Domain.Dtos;
using E_Ticaret.Domain.Enums;
using E_Ticaret.Domain.Interfaces.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace E_Ticaret.Application.Features.Payment;
public sealed record GetPaymentsQuery: IRequest<IQueryable<GetAllPaymentQueryResponse>>;



public sealed class GetAllPaymentQueryResponse : EntityDto
{
    public Guid OrderId { get; set; }

    public Guid UserId { get; set; }

    public string PaymentProvider { get; set; } = null!;

    public string PaymentReference { get; set; } = null!;

    public bool IsSuccess { get; set; }

    public DateTime PaidAt { get; set; }

    public decimal TotalPrice { get; set; }
    public OrderStatus Status { get; set; }
    public int ItemCount { get; set; }
}


internal sealed class GetPaymentsQueryHandler(IPaymentRepository paymentRepository) : IRequestHandler<GetPaymentsQuery, IQueryable<GetAllPaymentQueryResponse>>
{
    public Task<IQueryable<GetAllPaymentQueryResponse>> Handle(GetPaymentsQuery request, CancellationToken cancellationToken)
    {
        var paymentResponse = paymentRepository.Where(x => !x.IsDeleted).Include(x => x.Order).ThenInclude(x => x.Items).Select(x => new GetAllPaymentQueryResponse
        {


            OrderId = x.OrderId,
            UserId= x.Order.UserId,
            PaymentProvider=x.PaymentProvider,
            PaymentReference= x.PaymentReference,
            IsSuccess= x.IsSuccess,
            PaidAt= x.PaidAt,
            TotalPrice= x.Order.TotalPrice,
            Status= x.Order.Status,
            ItemCount= x.Order.Items.Count


        }).AsQueryable();
        return Task.FromResult(paymentResponse);
    
    
    }
}
