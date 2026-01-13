using E_Ticaret.Domain.Enums;
using E_Ticaret.Domain.Interfaces.Repositories;
using FluentValidation;
using GenericRepository;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TS.Result;

namespace E_Ticaret.Application.Features.Payment;
public sealed record FailPaymentCommand(Guid OrderId,string Reason) :IRequest<Result<string>>;


internal sealed class FailPaymentCommandHandler(IOrderRepository orderRepository, IPaymentRepository paymentRepository, IUnitOfWork unitOfWork) : IRequestHandler<FailPaymentCommand, Result<string>>
{
    public async Task<Result<string>> Handle(FailPaymentCommand request, CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetByExpressionAsync(x => x.Id == request.OrderId, cancellationToken);
        if(order is null)
        {
            return Result<string>.Failure("Sipariş Bulunamadı.");
        }

        order.Status = OrderStatus.Cancelled;
        orderRepository.Update(order);



        var payment = await paymentRepository.Where(x => x.OrderId == order.Id).OrderByDescending(x => x.CreatedAt).FirstOrDefaultAsync(cancellationToken);

        if (payment is not null)
        {
            payment.IsSuccess = false;
            payment.UpdatedAt = DateTimeOffset.UtcNow;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<string>.Succeed("Ödeme İptali Başarılı.") ;

    }
}



public sealed class FailPaymentValidator : AbstractValidator<FailPaymentCommand>
{
    public FailPaymentValidator()
    {
        RuleFor(x => x.OrderId).NotEmpty().NotNull().WithMessage("Boş Olamaz.");

        RuleFor(x => x.Reason).NotNull().NotEmpty().WithMessage("Ödeme İptali Sebebini Giriniz.");
    }
}