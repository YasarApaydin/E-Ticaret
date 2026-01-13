namespace E_Ticaret.Domain.Dtos;
    public class External3DSCompleteResponse
    {
    public bool IsSuccess { get; set; }
    public string? ProviderPaymentId { get; set; }
    public string? ErrorMessage { get; set; }
}

