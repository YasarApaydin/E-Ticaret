using E_Ticaret.Domain.Entities;
using E_Ticaret.Domain.Interfaces.Repositories;
using FluentValidation;
using GenericRepository;
using Mapster;
using MediatR;
using TS.Result;

namespace E_Ticaret.Application.Features.Product;
public sealed record CreateReturnRequestCommand(Guid OrderId,
    string Reason):IRequest<Result<string>>;


internal sealed class CreateReturnRequestCommandHandler(IUnitOfWork unitOfWork,IReturnRequestRepository returnRequestRepository) : IRequestHandler<CreateReturnRequestCommand, Result<string>>
{
    public async Task<Result<string>> Handle(CreateReturnRequestCommand request, CancellationToken cancellationToken)
    {

        var exitRequest = await returnRequestRepository.AnyAsync(x => x.OrderId == request.OrderId && !x.IsDeleted, cancellationToken);
        if (exitRequest)
        {
            return Result<string>.Failure("Bu Sipariş İçin Zaten İade Talebi Vardır.");
        }


        ReturnRequest returnRequest = request.Adapt<ReturnRequest>();
        await returnRequestRepository.AddAsync(returnRequest,cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<string>.Succeed("İade Talebiniz Başarıyla Oluşturuldu.");


    }
}


public sealed class CreateReturnRequestCommandValidator: AbstractValidator<CreateReturnRequestCommand>
{
    public CreateReturnRequestCommandValidator()
    {
        RuleFor(p => p.OrderId).NotEmpty().WithMessage("Sipariş Id Boş Olamaz.");
        RuleFor(p => p.OrderId).NotNull().WithMessage("Sipariş Id Boş Olamaz.");
        RuleFor(p => p.Reason).NotEmpty().WithMessage("İade Sebebi Boş Olamaz.");
        RuleFor(p => p.Reason).NotNull().WithMessage("İade Sebebi Boş Olamaz.");
        RuleFor(p => p.Reason).MinimumLength(5).WithMessage("İade Sebebi En az 5 Karakter Olmalıdır.");
    }
}