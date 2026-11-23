using Application.Commands.Services.CreateNewService;
using Application.Dto.Service;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/v1/services")]
public class ServiceController : ControllerBase
{
    private readonly IMediator _mediator;
    public ServiceController(IMediator mediator)
    {
        _mediator = mediator;
    }


    [HttpPost]
    [Authorize(Roles = "Admin, Owner")]
    public async Task<IActionResult> AddNewService([FromBody] NewServiceDto request)
    {
        await _mediator.Send(new CreateNewServiceCommand(request));
        return Ok(new
        {
            Message = "Service added successfully"
        });
    }
}