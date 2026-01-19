using E_Ticaret.Domain.Enums;
using E_Ticaret.Domain.Interfaces.Repositories;
using E_Ticaret.Infrastructure.Abstractions;
using FluentValidation;
using GenericRepository;
using MediatR;
using TS.Result;

namespace E_Ticaret.Application.Features.Order;
    public sealed record CancelOrderCommand(Guid OrderId):IRequest<Result<string>>;


internal sealed class CancelOrderCommandHandler(IOrderRepository orderRepository, IUnitOfWork unitOfWork,ICurrentUserService currentUserService) : IRequestHandler<CancelOrderCommand, Result<string>>
{
    public async Task<Result<string>> Handle(CancelOrderCommand request, CancellationToken cancellationToken)
    {

        if(!currentUserService.IsAuthenticated || currentUserService.UserId== Guid.Empty)
        {

            return Result<string>.Failure("Yetkisiz erişim veya kullanıcı bulunamadı.");
    }


        var order = await orderRepository.GetByExpressionWithTrackingAsync(x => x.Id == request.OrderId && x.UserId == currentUserService.UserId, cancellationToken);
        if(order is null)
        {
            return Result<string>.Failure("Sipariş Bulunamadı.");
        }

        if(order.Status is OrderStatus.Shipped
           or OrderStatus.Delivered)
        {
            return Result<string>.Failure("Bu Sipariş İptal Edilemez. Kargo veya Teslim Aşamasında.");
        }

        if (order.Status == OrderStatus.Cancelled)
        {
            return Result<string>.Failure("Ürün Zaten İptal Edilmiş.");
        }

        order.Status = OrderStatus.Cancelled;
        
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<string>.Succeed("Ürün Başarıyla İptal Edildi.");





    }
}
    

public sealed class CancelOrderCommandValidator : AbstractValidator<CancelOrderCommand>
{
    public CancelOrderCommandValidator()
    {
        RuleFor(x => x.OrderId).NotEmpty().NotNull().WithMessage("SiparişId Boş Olamaz.");
    }
}