using E_Ticaret.Domain.Dtos;
using E_Ticaret.Domain.Enums;
using E_Ticaret.Domain.Interfaces.Repositories;
using E_Ticaret.Infrastructure.Abstractions;
using GenericRepository;
using MediatR;
using TS.Result;

namespace E_Ticaret.Application.Features.Payment;
public sealed record Start3DSPaymentCommand(PaymentRequestDto PaymentRequest) :IRequest<Result<Start3DSPaymentResultDto>>;

internal sealed class Start3DSPaymentCommandHandler(IPaymentProvider paymentProvider,IOrderRepository orderRepository,IUnitOfWork unitOfWork) : IRequestHandler<Start3DSPaymentCommand, Result<Start3DSPaymentResultDto>>
{
    public async Task<Result<Start3DSPaymentResultDto>> Handle(Start3DSPaymentCommand request, CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetByExpressionAsync(x => x.Id == request.PaymentRequest.OrderId, cancellationToken);
        if(order is null)
        {
            return Result<Start3DSPaymentResultDto>.Failure("Sipariş Bulunamadı.");
        }
        if(order.Status != OrderStatus.Pending)
        {
            return Result<Start3DSPaymentResultDto>.Failure("Bu Sipariş İçin Ödeme Yapılamaz.");
        }
        var providerResponse = await paymentProvider.Start3DSAsync(request.PaymentRequest, cancellationToken);
        if (!providerResponse.IsRedirectRequired)
        {
            return Result<Start3DSPaymentResultDto>.Failure(
             providerResponse.ErrorMessage ?? "3D Secure başlatılamadı.");
        }

       
        order.Status = OrderStatus.Processing;
        orderRepository.Update(order);
         await unitOfWork.SaveChangesAsync(cancellationToken);



   


        return new Start3DSPaymentResultDto
        {HtmlContent=providerResponse.HtmlContent!,

        PaymentReference=providerResponse.ProviderPaymentId!
        };

    }
}
