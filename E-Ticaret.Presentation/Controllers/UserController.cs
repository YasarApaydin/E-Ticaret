using E_Ticaret.Application.Features.Users;
using E_Ticaret.Infrastructure.Authorization;
using E_Ticaret.Presentation.Abstractions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_Ticaret.Presentation.Controllers;
public sealed class UserController : ApiController
{
    public UserController(IMediator mediator) : base(mediator)
    {
    }


    [HttpGet]
    [RoleFilter("Admin")]
    public async Task<IActionResult> GetAll([FromQuery]  GetUsersQuery reguest, CancellationToken cancellationToken)
    {
        var response = await mediator.Send(reguest, cancellationToken);

        return Ok(response);
    }


    [HttpGet]
    [RoleFilter("User", "Admin", "SuperAdmin")]
    public async Task<IActionResult> GetQueryAddress(CancellationToken cancellation)
    {
        var response = await mediator.Send(new GetQueryAddressCommand(), cancellation);
        return Ok(response);
    }


    [HttpPost]
    [RoleFilter("User","Admin","SuperAdmin")]
    public async Task<IActionResult> PassiveUser([FromBody] PassiveUserCommand request,CancellationToken cancellationToken)
    {
        var response = await mediator.Send(request, cancellationToken);
        return response.IsSuccessful ? NoContent() : BadRequest(response);


    }


    [HttpPost]
    [RoleFilter("User", "Admin", "SuperAdmin")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordCommand request,CancellationToken cancellationToken)
    {
        var response = await mediator.Send(request, cancellationToken);
        return response.IsSuccessful ? NoContent() : BadRequest(response);

    }


    [HttpPost]
    [RoleFilter("User","Admin", "SuperAdmin")]
    public async Task<IActionResult> SoftDeleteAddress([FromBody] SoftDeleteAddressCommand request, CancellationToken cancellationToken)
    {
        var response = await mediator.Send(request, cancellationToken);
        return response.IsSuccessful ? Ok(response) : BadRequest(response);

    }
    [HttpPost]
    [RoleFilter("Admin", "SuperAdmin")]
    public async Task<IActionResult> SoftDeleteUser([FromBody] SoftDeleteUserCommand request, CancellationToken cancellationToken)
    {
        var response = await mediator.Send(request, cancellationToken);
        return response.IsSuccessful ? Ok(response) : BadRequest(response);

    }

    [HttpPost]
    [RoleFilter("User","Admin", "SuperAdmin")]
    public async Task<IActionResult> UpdateAddress([FromBody] UpdateAddressCommand request, CancellationToken cancellationToken)
    {
        var response = await mediator.Send(request, cancellationToken);
        return response.IsSuccessful ? Ok(response) : BadRequest(response);

    }



    [HttpPost]
    [RoleFilter("User", "Admin", "SuperAdmin")]
    public async Task<IActionResult> UpdateUser([FromBody] UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var response = await mediator.Send(request, cancellationToken);
        return response.IsSuccessful ? Ok(response) : BadRequest(response);

    }



    [HttpPost]
    [RoleFilter("User", "Admin", "SuperAdmin")]
    public async Task<IActionResult> CreateUserAddress([FromBody] CreateAdressCommand request,CancellationToken cancellationToken)
    {
        var response = await mediator.Send(request, cancellationToken);
        return response.IsSuccessful ? Ok(response) : BadRequest(response);
    }



    [HttpPost]
    [RoleFilter("Admin", "SuperAdmin")]
    public async Task<IActionResult> ActiveUser([FromBody] ActiveUserCommand request,CancellationToken cancellationToken)
    {

        var response = await mediator.Send(request, cancellationToken);
        return response.IsSuccessful ? Ok(response) : BadRequest(response);

    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordCommand request,CancellationToken cancellationToken)
    {
        var response = await mediator.Send(request, cancellationToken);
        return response.IsSuccessful ? Ok(response) : BadRequest(response);
    }



}



