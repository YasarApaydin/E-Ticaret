namespace E_Ticaret.Domain.Dtos;
public sealed record CreateProductRequestDto(string Name,
        string Description,
        decimal Price,
        int Stock,
        string ImageUrl);
