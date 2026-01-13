using E_Ticaret.Domain.Dtos;
using E_Ticaret.Domain.Entities;
using E_Ticaret.Domain.Interfaces.Repositories;
using E_Ticaret.Infrastructure.Abstractions;
using FluentValidation;
using GenericRepository;
using MediatR;
using TS.Result;

namespace E_Ticaret.Application.Features.Payment;
public sealed record Complete3DSPaymentCommand(string ConversationId,string PaymentId):IRequest<Result<CreatePaymentResultDto>>;


internal sealed class Complete3DSPaymentCommandHandler(IPaymentProvider paymentProvider,IPaymentRepository paymentRepository,IOrderRepository orderRepository,IUnitOfWork unitOfWork) : IRequestHandler<Complete3DSPaymentCommand, Result<CreatePaymentResultDto>>
{
    public async Task<Result<CreatePaymentResultDto>> Handle(Complete3DSPaymentCommand request, CancellationToken cancellationToken)
    {
        var comploteResponse = await paymentProvider.Complete3DSAsync(request.ConversationId,request.PaymentId,cancellationToken);


        if (!comploteResponse.IsSuccess)
        {
            return Result<CreatePaymentResultDto>.Failure(comploteResponse.ErrorMessage ?? "3DS Doğrulama Başarısız.");
        }

        var orderId = Guid.Parse(request.ConversationId);
        var order = await orderRepository.GetByExpressionAsync(x => x.Id == orderId, cancellationToken);
    


        if(order is null)
        {
            return Result<CreatePaymentResultDto>.Failure("Sipariş Bulunamadı.");
        }


        var payment = new E_Ticaret.Domain.Entities.Payment
        {
            OrderId = order.Id,
            PaymentProvider = "iyzico",
            PaymentReference = comploteResponse.ProviderPaymentId!,
            IsSuccess = true,
            PaidAt = DateTime.UtcNow
        };


        var existingPayment = await paymentRepository.FirstOrDefaultAsync(
    x => x.OrderId == order.Id && x.IsSuccess,
    cancellationToken);

        if (existingPayment != null)
        {
            return Result<CreatePaymentResultDto>.Failure("Bu sipariş için ödeme zaten tamamlanmış.");
        }



        await paymentRepository.AddAsync(payment, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return new CreatePaymentResultDto
        {
            IsSuccess = true,
            PaymentId= payment.Id.ToString(),
            PaymentReference= payment.PaymentReference,
            OrderId= order.Id,
        PaidAt=payment.PaidAt,
        Is3DSRequired=false
        };

    }
}



public class Complete3DSPaymentValidator : AbstractValidator<Complete3DSPaymentCommand>
{
    public Complete3DSPaymentValidator()
    {
        RuleFor(x => x.ConversationId).NotEmpty().NotNull().WithMessage("Boş Olamaz.");
        RuleFor(x => x.PaymentId).NotNull().NotEmpty().WithMessage("Boş Olamaz.");
    
    }
}


