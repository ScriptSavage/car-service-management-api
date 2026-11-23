using System.Security.Claims;
using Application.Commands.Employee.CreateNewEmployee;
using Application.Dto.ApplicationUser;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/v1/employees")]
public class EmployeeController : ControllerBase
{
    private readonly IMediator _mediator;

    public EmployeeController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("health")]
    [Authorize(Roles = "Employee")]
    public async Task<IActionResult> GetHealth()
    {
        return Ok(new
        {
            Message = "you are employee"
        });
    }


    [HttpPost]
    [Authorize(Roles = "Owner")]
    public async Task<IActionResult> AddNewEmployee([FromBody] ApplicationUserDto.RegisterNewUserDto newEmployee,CancellationToken token)
    {
        var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (ownerId is null)
        {
            return Unauthorized();
        }

        var newEmployeeId = await _mediator.Send(new CreateNewEmployeeCommand(ownerId, newEmployee), token);
        return StatusCode(StatusCodes.Status200OK, newEmployeeId);
    }

}