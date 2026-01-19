using E_Ticaret.Domain.Interfaces.Repositories;
using FluentValidation;
using GenericRepository;
using Mapster;
using MediatR;
using TS.Result;


namespace E_Ticaret.Application.Features.Product;
    public sealed record CreateProductCommand(string Name,
        string Description,
        decimal Price,
        int Stock,
        string ImageUrl,
        Guid CategoryId):IRequest<Result<string>>;



internal sealed class CreateProductCommandHandler(IUnitOfWork unitOfWork, IProductRepository productRepository,ICategoryRepository categoryRepository) : IRequestHandler<CreateProductCommand, Result<string>>
{
    public async Task<Result<string>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {


        var isCheck = await productRepository.AnyAsync(p => p.Name.ToLower() == request.Name.ToLower() && p.CategoryId == request.CategoryId && !p.IsDeleted, cancellationToken);

        if (isCheck)
        {
            return Result<string>.Failure("Bu Ürün Zaten Mevcut.");
        }

        var categorExists =  await categoryRepository.AnyAsync(x => x.Id == request.CategoryId && !x.IsDeleted,cancellationToken);

        if (!categorExists)
        {
            return Result<string>.Failure("Kategori Bulunamadı.");
        }


        E_Ticaret.Domain.Entities.Product product = request.Adapt<E_Ticaret.Domain.Entities.Product>();
        await   productRepository.AddAsync(product,cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<string>.Succeed("Ürün Başarıyla Oluşturuldu.");
    }
}
   


public sealed class CreateProductCommandValidator: AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(p => p.Name).NotNull().NotEmpty().WithMessage("Ürün Adı Boş Olamaz.");
 
        RuleFor(p => p.Name).MinimumLength(3).WithMessage("Ürün Adı En az 3 Karakter Olmalıdır.");
        RuleFor(p => p.Price).NotNull().NotEmpty().WithMessage("Ürün Fiyatı Boş Olamaz.");

        RuleFor(p => p.CategoryId).NotNull().NotEmpty().WithMessage("Category Boş Olamaz.");
      

        RuleFor(p => p.Price).GreaterThan(0).WithMessage("Ürün Fiyatı 0 Olamaz.");

        RuleFor(p => p.Stock).NotNull().NotEmpty().WithMessage("Ürün Stock Boş Olamaz.");

        RuleFor(p => p.Stock).GreaterThan(0).WithMessage("Ürün Miktarı 0 Olamaz.");


        RuleFor(p => p.Description).NotNull().NotEmpty().WithMessage("Ürün Acıklaması Boş Olamaz.");
     
        RuleFor(p => p.Description).MinimumLength(5).WithMessage("Ürün Acıklaması 5 Karakterden Az Olamaz.");
    }
}