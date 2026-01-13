using E_Ticaret.Domain.Enums;
using E_Ticaret.Domain.Interfaces.Repositories;
using E_Ticaret.Infrastructure.Abstractions;
using FluentValidation;
using GenericRepository;
using MediatR;
using TS.Result;

namespace E_Ticaret.Application.Features.Payment;
public  sealed record RefundPaymentCommand(Guid PaymentId,decimal Amount,string Reason) :IRequest<Result<string>>;


internal sealed class RefundPaymentCommandHandler(IPaymentRepository paymentRepository,IOrderRepository orderRepository,IUnitOfWork unitOfWork) : IRequestHandler<RefundPaymentCommand, Result<string>>
{
    public async Task<Result<string>> Handle(RefundPaymentCommand request, CancellationToken cancellationToken)
    {
        var payment = await paymentRepository
    .GetByExpressionWithTrackingAsync(
        x => x.Id == request.PaymentId,
        cancellationToken);


        if(payment is null || !payment.IsSuccess)
        {
            return Result<string>.Failure("İade Edilecek Kargo Bulunamadı.");

        }

        var order = await orderRepository.GetByExpressionAsync(X => X.Id == payment.OrderId, cancellationToken);
        if(order is not null)
        {
            order.Status = OrderStatus.Cancelled;
        }

        payment.UpdatedAt = DateTimeOffset.UtcNow;
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<string>.Succeed("İşlem Başarılı.");


    }
}


public sealed class RefundPaymentValidator : AbstractValidator<RefundPaymentCommand>
{
    public RefundPaymentValidator()
    {
        RuleFor(x => x.PaymentId).NotNull().NotEmpty().WithMessage("Boş Olamaz.");
        RuleFor(x => x.Amount).NotEmpty().NotNull().WithMessage("Miktar Boş Olamaz.");

        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("Miktar 0 dan Büyük Olmalıdır.");
        RuleFor(x => x.Reason).NotNull().NotEmpty().WithMessage("İadenin Bir Sebebi Olmalıdır.");
    }
}
