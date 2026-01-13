namespace E_Ticaret.Domain.Dtos
{
    public class External3DSResponse
    {
        public bool IsRedirectRequired { get; set; }
        public string? HtmlContent { get; init; }
        public string? ProviderPaymentId { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
