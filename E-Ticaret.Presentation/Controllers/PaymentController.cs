using E_Ticaret.Application.Features.Payment;
using E_Ticaret.Domain.Dtos;
using E_Ticaret.Presentation.Abstractions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_Ticaret.Presentation.Controllers;
public sealed class PaymentController : ApiController
{
    public PaymentController(IMediator mediator) : base(mediator)
    {
    }


    [HttpPost]
    public async Task<IActionResult> Pay([FromBody] PaymentRequestDto request,CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreatePaymentCommand(request), cancellationToken);

        return result.IsSuccessful ? Ok(result) : BadRequest(result);
    }




    [HttpGet]
    public async Task<IActionResult> GetPaymentById([FromQuery] Guid paymentId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPaymentByIdQuery(paymentId), cancellationToken);

        return result.IsSuccessful ? Ok(result) : BadRequest(result);
    }







    [HttpPost]
    public async Task<IActionResult> Start3DS([FromBody] PaymentRequestDto request,CancellationToken cancellation)
    {
        var result = await mediator.Send(new Start3DSPaymentCommand(request), cancellation);
        return Content(result.Data!.HtmlContent, "text/html");

    }


    [AllowAnonymous]
    [HttpPost("/api/payment/iyzico/3ds-callback")]
    public async Task<IActionResult> Iyzico3DSCallback([FromForm] string conversationId,
    [FromForm] string paymentId,
    [FromForm] string conversationData, CancellationToken cancellationToken)
    {

        var result = await mediator.Send(
         new Complete3DSPaymentCommand(
             conversationId,
             paymentId
         ),
         cancellationToken
     );
        if (!result.IsSuccessful)
        {
            return Content("<h3>3D Secure başarısız</h3>", "text/html");
        }



        return Content(@"
        <html>
            <body>
                <h3>3D Secure tamamlandı</h3>
                <script>
                    window.location.href = 'https://frontend-site/success';
                </script>
            </body>
        </html>
    ", "text/html");
    }




    [HttpPost]
    public async Task<IActionResult> FailPayment(
    [FromBody] FailPaymentCommand command,
    CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);
        return result.IsSuccessful ? Ok(result) : BadRequest(result);
    }


    [HttpPost]
    public async Task<IActionResult> Cancel([FromBody] CancelPaymentCommand command,CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);
        return result.IsSuccessful ? Ok(result) : BadRequest(result);
    }

   
    [HttpPost]
    public async Task<IActionResult> Refund([FromBody] RefundPaymentCommand command,CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);
        return result.IsSuccessful ? Ok(result) : BadRequest(result);
    }


    [AllowAnonymous]
    [HttpPost("complete-3ds-debug")]
    public async Task<IActionResult> Complete3DSDebug([FromBody] Complete3DSPaymentCommand command,CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken);
        return result.IsSuccessful ? Ok(result) : BadRequest(result);
    }



}
