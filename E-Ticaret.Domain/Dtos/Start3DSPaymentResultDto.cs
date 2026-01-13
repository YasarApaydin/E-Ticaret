namespace E_Ticaret.Domain.Dtos;
public record Start3DSPaymentResultDto
{
    public string HtmlContent { get; init; } = null!;
    public string PaymentReference { get; init; } = null!;
}
