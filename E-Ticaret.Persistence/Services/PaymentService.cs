using E_Ticaret.Domain.Dtos;
using E_Ticaret.Domain.Entities;
using E_Ticaret.Domain.Interfaces.Repositories;
using E_Ticaret.Infrastructure.Abstractions;
using GenericRepository;
using Microsoft.AspNetCore.Identity;
using TS.Result;

namespace E_Ticaret.Persistence.Services;
internal sealed class PaymentService(IOrderRepository orderRepository,UserManager<AppUser> userManager,IAddressRepository addressRepository,IPaymentProvider paymentProvider,IPaymentRepository paymentRepository,IUnitOfWork unitOfWork) : IPaymentService
{


    public Task HandleIyzicoWebhookAsync(string body, IDictionary<string, string> headers, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    public async Task<Result<CreatePaymentResultDto>> ProcessPaymentAsync(PaymentRequestDto request, CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetByExpressionAsync(x => x.Id==request.OrderId, cancellationToken);
        if(order is null)
        {
            return Result<CreatePaymentResultDto>.Failure("Sipariş Bulunamadı.");
        }

        var user = await userManager.FindByIdAsync(order.UserId.ToString());
        if(user  is null)
        {
            return Result<CreatePaymentResultDto>.Failure("Kullanıcı Bulunamadı.");
        }

        var address = await addressRepository.GetByExpressionAsync(x => x.UserId == user.Id && x.IsDefault, cancellationToken);
    
    if(address is null)
        {
            return Result<CreatePaymentResultDto>.Failure("Varsayılan Adress Bulunamadı.");
        }
        var providerResponse = await paymentProvider.PayAsync(request, cancellationToken);

        var payment = new Payment
        {
            OrderId = order.Id,
            PaymentProvider= "iyzico",
            PaymentReference = providerResponse.ProviderPaymentId ?? Guid.NewGuid().ToString(),
            IsSuccess = providerResponse.IsSuccess,
            PaidAt =  DateTime.UtcNow
        };

        await paymentRepository.AddAsync(payment,cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreatePaymentResultDto
        {
            IsSuccess = payment.IsSuccess,
            PaymentId = payment.Id.ToString(),
            PaymentReference = payment.PaymentReference,
            OrderId = order.Id,
            PaidAt = payment.PaidAt,
            Is3DSRequired = providerResponse.ErrorMessage == "3DS_REQUIRED"
        };


    }
}
