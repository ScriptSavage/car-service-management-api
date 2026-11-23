using Application.Dto.Employee;
using MediatR;

namespace Application.Queries.Employees.GetOwnerEmployees;

public record GetOwnerEmployeesQuery(string UserId) : IRequest<IEnumerable<EmployeeDto.Response>>
{
}