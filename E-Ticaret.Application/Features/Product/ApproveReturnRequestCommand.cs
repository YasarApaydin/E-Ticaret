using E_Ticaret.Domain.Interfaces.Repositories;
using FluentValidation;
using GenericRepository;
using MediatR;
using TS.Result;

namespace E_Ticaret.Application.Features.Product;
public sealed record ApproveReturnRequestCommand(Guid OrderId,string Reason):IRequest<Result<string>>;


internal sealed class ApproveReturnRequestCommandHandler(IUnitOfWork unitOfWork,IReturnRequestRepository returnRequestRepository):IRequestHandler<ApproveReturnRequestCommand, Result<string>>
{
    public async Task<Result<string>> Handle(ApproveReturnRequestCommand request, CancellationToken cancellationToken)
    {
        var returnRequest = await returnRequestRepository.GetByExpressionWithTrackingAsync(p => p.OrderId == request.OrderId && !p.IsDeleted, cancellationToken);
        if (returnRequest is null)
        {
            return Result<string>.Failure("İade Talebi Bulunamadı.");
        }
        if (returnRequest.IsApproved)
        {
            return Result<string>.Failure("İade Talebi Zaten Onaylanmış.");
        }
        returnRequest.IsApproved = true;
        returnRequest.Reason = request.Reason ?? returnRequest.Reason;
         returnRequestRepository.Update(returnRequest);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<string>.Succeed("İade Talebi Başarıyla Onaylandı.");
    }
}




public sealed class ApproveReturnRequestCommandValidator : AbstractValidator<ApproveReturnRequestCommand>
{
    public ApproveReturnRequestCommandValidator()
    {
        RuleFor(p => p.OrderId).NotEmpty().NotNull().WithMessage("İade Edilecek Ürün Bulunamadı.");
        RuleFor(p => p.Reason).NotEmpty().NotNull().WithMessage("İade Edeceğiniz Ürünün Nedenini Giriniz.");

    }
}