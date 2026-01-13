using E_Ticaret.Domain.Interfaces.Repositories;
using GenericRepository;
using MediatR;
using TS.Result;

namespace E_Ticaret.Application.Features.Payment;
public sealed record CancelPaymentCommand(Guid OrderId) :IRequest<Result<string>>;


internal sealed class CancelPaymentCommandHandler(IOrderRepository orderRepository,IUnitOfWork unitOfWork,IPaymentRepository paymentRepository) : IRequestHandler<CancelPaymentCommand, Result<string>>
{
    public async Task<Result<string>> Handle(CancelPaymentCommand request, CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetByExpressionAsync(x => x.Id == request.OrderId, cancellationToken);

        if(order is null)
        {
            return Result<string>.Failure("Sipariş Bulunamadı.");
        }


        if (order.Status == Domain.Enums.OrderStatus.Delivered)
        {
            return Result<string>.Failure("Teslim edilmiş siparişler iptal edilemez.İade Yapılmalıdır.");
        }

        if(order.Status== Domain.Enums.OrderStatus.Cancelled)
        {
            return Result<string>.Failure("Sipariş Zaten İptal Edilmiş.");
        }
    

        order.Status= Domain.Enums.OrderStatus.Cancelled;
        orderRepository.Update(order);

        var payment = await paymentRepository.FirstOrDefaultAsync(
           x => x.OrderId == order.Id,
           cancellationToken);

        if (payment is not null)
        {
            payment.IsSuccess = false;
        
            payment.UpdatedAt = DateTimeOffset.UtcNow;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<string>.Succeed("Siparişiz Başarıyla İptal Edildi.");



    }
}
