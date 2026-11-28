using System.Security.Claims;
using Application.Commands.Workshop.CreateNewWorkshop;
using Application.Commands.Workshop.ModifyWorkshop;
using Application.Dto.Workshop;
using Application.Queries.Employees.GetOwnerEmployees;
using Application.Queries.Services.GetAllWorkshopServices;
using Application.Queries.Workshops.GetAllWorkshops;
using Application.Queries.Workshops.GetWorkshop;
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

    [HttpGet]
    public async Task<IActionResult> GetAllWorkshops(CancellationToken ct)
    {
        var workshops = await _mediator.Send(new GetAllWorkshopsQuery(),ct);
        return Ok(workshops);
    }

    [HttpGet("{workshopId:long}")]
    public async Task<IActionResult> GetWorkshopById([FromRoute] long workshopId, CancellationToken ct)
    {
        var workshop = await _mediator.Send(new GetWorkshopQuery(workshopId), ct);
        return Ok(workshop);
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

    [HttpGet("employees")]
    [Authorize(Roles = "Owner")]
    public async Task<IActionResult> GetOwnerEmployees(CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null)
        {
            return Unauthorized();
        }

        var ownerEmployees = await _mediator.Send(new GetOwnerEmployeesQuery(userId),ct);
        return Ok(ownerEmployees);
    }

    [HttpGet("{workshopId:long}/services")]
    public async Task<IActionResult> GetAllWorkshopServices([FromRoute] long workshopId, CancellationToken ct)
    {
        var workshopServices = await _mediator.Send(new GetAllWorkshopServicesQuery(workshopId),ct);
        return Ok(workshopServices);
    }


}