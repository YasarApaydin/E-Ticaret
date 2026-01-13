namespace E_Ticaret.Domain.Dtos;
public sealed record CreateProductVariantRequest(
    string VariantName,
    decimal Price,
    int Stock,
    string? StockCode
);