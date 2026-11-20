using System.Security.Claims;
using Application.Commands.Workshop;
using Application.Commands.Workshop.CreateNewWorkshop;
using Application.Commands.Workshop.ModifyWorkshop;
using Application.Dto.Workshop;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/v1/workshops")]
public class WorkshopController : ControllerBase
{
    private readonly IMediator _mediator;

    public WorkshopController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [Authorize(Roles = "Owner")]
    public async Task<IActionResult> AddNewWorkshop([FromBody] NewWorkshopDto request,CancellationToken ct)
    {
        var user = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (user is null)
        {
            return Unauthorized();
        }
        
        var newWorkshopId =  await _mediator.Send(new CreateNewWorkshopCommand(user,request),ct);
        return Created("api/v1/workshops", newWorkshopId);
    }


    [HttpPatch]
    [Authorize(Roles = "Owner")]
    public async Task<IActionResult> ModifyWorkshop([FromBody] NewWorkshopDto request, CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null)
        {
            return Unauthorized();
        }
        
        await _mediator.Send(new ModifyWorkshopCommand(userId,request),ct);
        return StatusCode(StatusCodes.Status204NoContent);
    }
}