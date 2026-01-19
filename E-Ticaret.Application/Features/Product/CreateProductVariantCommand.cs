using E_Ticaret.Domain.Entities;
using E_Ticaret.Domain.Interfaces.Repositories;
using FluentValidation;
using GenericRepository;
using Mapster;
using MediatR;
using TS.Result;

namespace E_Ticaret.Application.Features.Product;
public sealed record CreateProductVariantCommand(Guid ProductId,
    string VariantName,
    decimal Price,
    int Stock,
    string? StockCode):IRequest<Result<string>>;


internal sealed class CreateProductVariantCommandHandler(IUnitOfWork unitOfWork,IProductRepository productRepository,IProductVariantRepository productVariantRepository) : IRequestHandler<CreateProductVariantCommand, Result<string>>
{
    public async Task<Result<string>> Handle(CreateProductVariantCommand request, CancellationToken cancellationToken)
    {



        var isCheck = await productVariantRepository.AnyAsync(p => p.ProductId == request.ProductId && p.VariantName.ToLower() == request.VariantName.ToLower() ,cancellationToken);


        if (isCheck)
        {
            return Result<string>.Failure("Bu İsimde Ürün Variantı Zaten Mevcut.");
        }


        var productExits = await productRepository.AnyAsync(x => x.Id == request.ProductId && !x.IsDeleted, cancellationToken);

        if (!productExits)
        {
            return Result<string>.Failure("Ürün Bulunamadı.");
        }

        ProductVariant productVariant = request.Adapt<ProductVariant>();


       await productVariantRepository.AddAsync(productVariant,cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<string>.Succeed("Ürün Varyantı Başarıyla Oluşturuldu.");
    }
}




public sealed class CreateProductVariantCommandValidator : AbstractValidator<CreateProductVariantCommand>
{
    public CreateProductVariantCommandValidator()
    {
        RuleFor(p => p.VariantName).NotEmpty().WithMessage("Ürün Varyant Adı Boş Olamaz.");
        RuleFor(p => p.VariantName).NotNull().WithMessage("Ürün Varyant Adı Boş Olamaz.");
        RuleFor(p => p.VariantName).MinimumLength(3).WithMessage("Ürün Varyant Adı En az 3 Karakter Olmalıdır.");
        RuleFor(p => p.Price).NotEmpty().WithMessage("Ürün Fiyatı Boş Olamaz.");
        RuleFor(p => p.Price).NotNull().WithMessage("Ürün Fiyatı Boş Olamaz.");
      
        RuleFor(p => p.ProductId).NotEmpty().WithMessage("ProductId Boş Olamaz.");
        RuleFor(p => p.ProductId).NotNull().WithMessage("ProductId Boş Olamaz.");
        RuleFor(p => p.Price).GreaterThan(0).WithMessage("Ürün Fiyatı 0 Olamaz.");
        RuleFor(p => p.Stock).NotEmpty().WithMessage("Ürün Stock Boş Olamaz.");
        RuleFor(p => p.Stock).NotNull().WithMessage("Ürün Stock Boş Olamaz.");
        RuleFor(p => p.Stock).GreaterThan(0).WithMessage("Ürün Miktarı 0 Olamaz.");
    }
}