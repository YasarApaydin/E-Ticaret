using E_Ticaret.Domain.Dtos;
using E_Ticaret.Domain.Enums;
using E_Ticaret.Domain.Interfaces.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TS.Result;

namespace E_Ticaret.Application.Features.Payment;
public sealed record GetPaymentByIdQuery(Guid PaymentId):IRequest<Result<GetPaymentByIdResponse>>;



public sealed class GetPaymentByIdResponse:EntityDto
{
    public PaymentInfoDto Payment { get; set; } = null!;
    public OrderInfoDto Order { get; set; } = null!;
    public UserInfoDto User { get; set; } = null!;
    public AddressDto? Address { get; set; } = null!;
    public List<OrderItemDto> Items { get; set; } = new();
}

public sealed class AddressDto
{
    public string Addressheader { get; set; } = default!;
    public string AddressLine1 { get; set; } = null!;
    public string? AddressLine2 { get; set; }
    public string City { get; set; } = null!;
    public string PostalCode { get; set; } = null!;
    public string Country { get; set; } = null!;
    public string? Description { get; set; }
    public bool IsDefault { get; set; }
}




public sealed class PaymentInfoDto
{
    public Guid PaymentId { get; set; }
    public string PaymentProvider { get; set; } = null!;
    public string PaymentReference { get; set; } = null!;
    public bool IsSuccess { get; set; }
    public DateTime PaidAt { get; set; }
}
public sealed class OrderInfoDto
{
    public Guid OrderId { get; set; }
    public OrderStatus Status { get; set; }
    public decimal TotalPrice { get; set; }
}
public sealed class UserInfoDto
{
    public Guid UserId { get; set; }
    public string FullName { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public string Email { get; set; } = null!;
}
public sealed class OrderItemDto
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal => Quantity * UnitPrice;
}


internal sealed class GetPaymentByIdQueryHandler(IPaymentRepository paymentRepository) : IRequestHandler<GetPaymentByIdQuery, Result<GetPaymentByIdResponse>>
{
    public async Task<Result<GetPaymentByIdResponse>> Handle(GetPaymentByIdQuery request, CancellationToken cancellationToken)
    {
        var result = await paymentRepository
     .Where(p => p.Id == request.PaymentId && !p.IsDeleted)
     .Select(p => new GetPaymentByIdResponse
     {
         Payment = new PaymentInfoDto
         {
             PaymentId = p.Id,
             PaymentProvider = p.PaymentProvider,
             PaymentReference = p.PaymentReference,
             IsSuccess = p.IsSuccess,
             PaidAt = p.PaidAt
         },
         Order = new OrderInfoDto
         {
             OrderId = p.Order.Id,
             Status = p.Order.Status,
             TotalPrice = p.Order.TotalPrice
         },
         User = new UserInfoDto
         {
             UserId = p.Order.User.Id,
             FullName = p.Order.User.FirstName + " " + p.Order.User.LastName,
             Email = p.Order.User.Email!,
             PhoneNumber = p.Order.User.PhoneNumber!
         },
         Address = p.Order.User.UserAddresses
             .Where(a => a.IsDefault)
             .Select(a => new AddressDto
             {
                 Addressheader = a.Addressheader,
                 AddressLine1 = a.AddressLine1,
                 AddressLine2 = a.AddressLine2,
                 City = a.City,
                 PostalCode = a.PostalCode,
                 Country = a.Country,
                 Description = a.Description,
                 IsDefault = a.IsDefault
             })
             .FirstOrDefault()!,
         Items = p.Order.Items.Select(i => new OrderItemDto
         {
             ProductId = i.ProductId,
             ProductName = i.Product.Name,
             Quantity = i.Quantity,
             UnitPrice = i.UnitPrice
         }).ToList()
     })
     .FirstOrDefaultAsync(cancellationToken);
        if (result is null)
        {
            return Result<GetPaymentByIdResponse>.Failure("Payment not found");
        }

        return Result<GetPaymentByIdResponse>.Succeed(result);

    }
}
