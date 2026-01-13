namespace E_Ticaret.Domain.Dtos;
    public class ExternalPaymentResponse
    {
    public bool IsSuccess { get; set; }
    public string? ProviderPaymentId { get; set; }
    public string? ErrorMessage { get; set; }


 
}

