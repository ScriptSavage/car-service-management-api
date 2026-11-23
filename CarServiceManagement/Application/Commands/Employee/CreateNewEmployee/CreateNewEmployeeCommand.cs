using Application.Dto.ApplicationUser;
using MediatR;

namespace Application.Commands.Employee.CreateNewEmployee;

public record CreateNewEmployeeCommand(string OwnerId, ApplicationUserDto.RegisterNewUserDto NewEmployee): IRequest<long>
{
}