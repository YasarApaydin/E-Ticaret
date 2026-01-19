using E_Ticaret.Application.Features.Roles;
using E_Ticaret.Domain.Dtos;
using E_Ticaret.Infrastructure.Authorization;
using E_Ticaret.Presentation.Abstractions;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace E_Ticaret.Presentation.Controllers;

    public sealed class RolesController : ApiController
    {
        public RolesController(IMediator mediator) : base(mediator)
        {
        }

        [HttpPost]
    [RoleFilter("Admin", "SuperAdmin")]
    public async Task<IActionResult> Create(CreateRoleRequest dto,CancellationToken cancellationToken)
        {
           var response= await mediator.Send(new CreateRoleCommand(dto.Name), cancellationToken);
            if (response.IsSuccessful)
            {
                return NoContent();
            }
            else
            {
            return BadRequest(response);
            }
        }

        [HttpGet]
        [EnableRateLimiting("DefaultPolicy")]
    [RoleFilter("Admin", "SuperAdmin")]
    public async Task<IActionResult> GetAll([FromQuery] GetRolesQuery reguest,CancellationToken cancellationToken)
        {
         var response = await mediator.Send(reguest,cancellationToken);

            return Ok(response);
        }


    [HttpDelete("{id:guid}")]
    [RoleFilter("Admin", "SuperAdmin")]
    public async Task<IActionResult> RemoveById( Guid id, CancellationToken cancellationToken)
        {
          var response= await mediator.Send(new RemoveRoleCommand(id), cancellationToken);
        if (!response.IsSuccessful)
        {
            return NotFound(response);
        }

        return NoContent();
    }

    }
