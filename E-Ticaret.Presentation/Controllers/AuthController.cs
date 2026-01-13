using E_Ticaret.Application.Features.Auth;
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
            if (response.IsSuccessful)
            {
                return Ok(response);
            }
            else
            {
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }

        }


        [HttpPost]
        [EnableRateLimiting("Register")]
        [AllowAnonymous]
    public async Task<IActionResult> Register(RegisterCommand registerCommand,CancellationToken cancellationToken)
        {
           var response= await mediator.Send(registerCommand, cancellationToken);
        if (response.IsSuccessful)
        {
            return Ok(response);
        }
        else
        {
            return StatusCode(StatusCodes.Status500InternalServerError, response);
        }
    }



        [HttpPost]
        [AllowAnonymous]
    public async Task<IActionResult> VerifyEmail([FromBody] VerifyEmailCommand command,CancellationToken cancellationToken)
        {
            var response = await mediator.Send(command, cancellationToken);
        if (response.IsSuccessful)
        {
            return Ok(response);
        }
        else
        {
            return StatusCode(StatusCodes.Status500InternalServerError, response);
        }
    }

    [HttpPost("refresh-token")]
    [AllowAnonymous]
    public async Task<IActionResult> RefreshToken(CancellationToken cancellation)
    {
        var response = await mediator.Send(new RefreshTokenCommand(), cancellation);

        if (response.IsSuccessful)
        {
            return Ok(response);

        }

        return Unauthorized(response);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        var response = await mediator.Send(new LogoutCommand(),cancellationToken);

        if (response.IsSuccessful)
        {
            return Ok(response);

        }

        return BadRequest(response);

    }




}

