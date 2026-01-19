namespace E_Ticaret.Domain.Dtos;
public sealed record UpdateProductRequest(string Name,
        string Description,
        decimal Price,
        int Stoct,
        string ImageUrl,
        Guid CategoryId);