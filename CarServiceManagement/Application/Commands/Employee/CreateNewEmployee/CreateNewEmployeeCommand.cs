using Application.Dto.ApplicationUser;
using MediatR;

namespace Application.Commands.Employee.CreateNewEmployee;

public record CreateNewEmployeeCommand(ApplicationUserDto.RegisterNewUserDto NewEmployee): IRequest<long>
{
}