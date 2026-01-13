using E_Ticaret.Application.Features.Users;
using E_Ticaret.Presentation.Abstractions;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace E_Ticaret.Presentation.Controllers;
public sealed class UserController : ApiController
{
    public UserController(IMediator mediator) : base(mediator)
    {
    }


    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery]  GetUsersQuery reguest, CancellationToken cancellationToken)
    {
        var response = await mediator.Send(reguest, cancellationToken);

        return Ok(response);
    }


    [HttpGet]
    public async Task<IActionResult> GetQueryAddress([FromQuery] GetQueryAddressCommand request,CancellationToken cancellation)
    {
        var response = await mediator.Send(request, cancellation);
        return Ok(response);
    }


    [HttpPost]
    public async Task<IActionResult> PassiveUser([FromBody] PassiveUserCommand request,CancellationToken cancellationToken)
    {
        var response = await mediator.Send(request, cancellationToken);
        return response.IsSuccessful ? Ok(response) : BadRequest(response);

    }


    [HttpPost]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordCommand request,CancellationToken cancellationToken)
    {
        var response = await mediator.Send(request, cancellationToken);
        return response.IsSuccessful ? Ok(response) : BadRequest(response);

    }


    [HttpPost]
    public async Task<IActionResult> SoftDeleteAddress([FromBody] SoftDeleteAddressCommand request, CancellationToken cancellationToken)
    {
        var response = await mediator.Send(request, cancellationToken);
        return response.IsSuccessful ? Ok(response) : BadRequest(response);

    }
    [HttpPost]
    public async Task<IActionResult> SoftDeleteUser([FromBody] SoftDeleteUserCommand request, CancellationToken cancellationToken)
    {
        var response = await mediator.Send(request, cancellationToken);
        return response.IsSuccessful ? Ok(response) : BadRequest(response);

    }

    [HttpPost]
    public async Task<IActionResult> UpdateAddress([FromBody] UpdateAddressCommand request, CancellationToken cancellationToken)
    {
        var response = await mediator.Send(request, cancellationToken);
        return response.IsSuccessful ? Ok(response) : BadRequest(response);

    }



    [HttpPost]
    public async Task<IActionResult> UpdateUser([FromBody] UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var response = await mediator.Send(request, cancellationToken);
        return response.IsSuccessful ? Ok(response) : BadRequest(response);

    }



    [HttpPost]
    public async Task<IActionResult> CreateUserAddress([FromBody] CreateAdressCommand request,CancellationToken cancellationToken)
    {
        var response = await mediator.Send(request, cancellationToken);
        return response.IsSuccessful ? Ok(response) : BadRequest(response);
    }



    [HttpPost]
    public async Task<IActionResult> ActiveUser([FromBody] ActiveUserCommand request,CancellationToken cancellationToken)
    {

        var response = await mediator.Send(request, cancellationToken);
        return response.IsSuccessful ? Ok(response) : BadRequest(response);

    }

    [HttpPost]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordCommand request,CancellationToken cancellationToken)
    {
        var response = await mediator.Send(request, cancellationToken);
        return response.IsSuccessful ? Ok(response) : BadRequest(response);
    }



}



