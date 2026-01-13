using E_Ticaret.Domain.Dtos;
using E_Ticaret.Infrastructure.Abstractions;
using MediatR;
using System.Text.Json;
using TS.Result;

namespace E_Ticaret.Application.Features.Payment;
public sealed record HandlePaymentWebhookCommand(string Body,
    IDictionary<string, string> Headers):IRequest<Result<string>>;


internal sealed class HandlePaymentWebhookCommandHandler(IPaymentProvider paymentProvider, IMediator mediator) : IRequestHandler<HandlePaymentWebhookCommand, Result<string>>
{
    public async Task<Result<string>> Handle(HandlePaymentWebhookCommand request, CancellationToken cancellationToken)
    {

        var isvalid = await paymentProvider.ValidateWebhookAsync(request.Body, request.Headers);
        if (!isvalid)
        {            return Result<string>.Failure("Webhook doğrulaması başarısız.");

        }



        var payload = JsonSerializer.Deserialize<IyzicoWebhookDto>(request.Body)!;

        if(payload is null)
        {
            return Result<string>.Failure("Webhook İçeriği Okunamadı.");
        }



        if (payload.Status == "success")
        {
            await mediator.Send(new Complete3DSPaymentCommand(
                payload.ConversationId,
                payload.PaymentId!
            ), cancellationToken);
        }
        else
        {
            await mediator.Send(new FailPaymentCommand(
                Guid.Parse(payload.ConversationId),
                payload.ErrorMessage ?? "Ödeme başarısız"
            ), cancellationToken);
        }

        return Result<string>.Succeed("Ödeme Başarılı.");

    }
}