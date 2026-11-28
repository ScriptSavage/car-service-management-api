using System.Security.Claims;
using Application.Commands.Services.AddServiceToWorkshop;
using Application.Commands.Services.ChangeServicePrice;
using Application.Commands.Services.DeleteServiceFromWorkshop;
using Application.Dto.Service;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/v1/workshop-services")]
public class WorkshopServiceController : ControllerBase
{
    private readonly IMediator _mediator;

    public WorkshopServiceController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("{serviceId:long}")]
    [Authorize(Roles = "Owner")]
    public async Task<IActionResult> AddServiceToWorkshop([FromBody] WorkshopServiceDto request, long serviceId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null)
        {
            return Unauthorized();
        }

        var result = await _mediator.Send(new AddServiceToWorkshopCommand(userId,serviceId,request));
        
        return Ok(result);
    }

    [HttpPatch("{serviceId:long}")]
    [Authorize(Roles = "Owner")]
    public async Task<IActionResult> ChangeServicePrice([FromBody] NewServicePriceDto request, long serviceId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null)
        {
            return Unauthorized();
        }

        await _mediator.Send(new ChangeServicePriceCommand(userId, serviceId, request));
        return NoContent();
    }

    [HttpDelete("{serviceId:long}")]
    [Authorize(Roles = "Owner")]
    public async Task<IActionResult> DeleteServiceFromWorkshop([FromRoute] long serviceId)
    {
        var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (ownerId is null)
        {
            return Unauthorized();
        }

        await _mediator.Send(new DeleteServiceFromWorkshopCommand(ownerId, serviceId), CancellationToken.None);
        return NoContent();
    }

}