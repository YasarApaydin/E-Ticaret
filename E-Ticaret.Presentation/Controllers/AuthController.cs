using E_Ticaret.Application.Features.Auth;
using E_Ticaret.Infrastructure.Authorization;
using E_Ticaret.Presentation.Abstractions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.Tasks;
using TS.Result;

namespace E_Ticaret.Presentation.Controllers;
    
    public sealed class AuthController : ApiController
    {
        public AuthController(IMediator mediator) : base(mediator)
        {
        }




        [HttpPost]
        [EnableRateLimiting("Login")]
        [AllowAnonymous]
    public async Task<IActionResult> Login(LoginCommand registerCommand, CancellationToken cancellationToken)
        {
            var response = await mediator.Send(registerCommand, cancellationToken);
        return response.IsSuccessful ? Ok(response) : Unauthorized(response);

        }


        [HttpPost]
        [EnableRateLimiting("Register")]
        [AllowAnonymous]
    public async Task<IActionResult> Register(RegisterCommand registerCommand,CancellationToken cancellationToken)
        {
           var response= await mediator.Send(registerCommand, cancellationToken);
        return response.IsSuccessful ? Ok(response) : BadRequest(response);
    }



        [HttpPost]
        [AllowAnonymous]
    public async Task<IActionResult> VerifyEmail([FromBody] VerifyEmailCommand command,CancellationToken cancellationToken)
        {
            var response = await mediator.Send(command, cancellationToken);
        return response.IsSuccessful ? Ok(response) : BadRequest(response);
    }

    [HttpPost("refresh-token")]
    [AllowAnonymous]
    public async Task<IActionResult> RefreshToken(CancellationToken cancellation)
    {
        var response = await mediator.Send(new RefreshTokenCommand(), cancellation);

        return response.IsSuccessful ? Ok(response) : Unauthorized(response);

    }

    [HttpPost("logout")]
    [RoleFilter("Admin","User", "SuperAdmin")]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        var response = await mediator.Send(new LogoutCommand(),cancellationToken);

        return response.IsSuccessful ? Ok(response) : BadRequest(response);

    }




}

