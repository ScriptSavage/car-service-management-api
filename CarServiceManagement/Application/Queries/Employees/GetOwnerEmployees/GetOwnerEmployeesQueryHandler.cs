using Application.Dto.Employee;
using Infrastructure.Repositories.EmployeeRepo;
using Infrastructure.Repositories.WorkshopRepo;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Queries.Employees.GetOwnerEmployees;

public class GetOwnerEmployeesQueryHandler : IRequestHandler<GetOwnerEmployeesQuery,IEnumerable<EmployeeDto.Response>>
{
    private readonly UserManager<Infrastructure.Entities.ApplicationUser> _userManager;
    private readonly IWorkshopRepository  _workshopRepository;
    private readonly IEmployeeRepository _employeeRepository;

    public GetOwnerEmployeesQueryHandler(UserManager<Infrastructure.Entities.ApplicationUser> userManager, 
        IWorkshopRepository workshopRepository, 
        IEmployeeRepository employeeRepository)
    {
        _userManager = userManager;
        _workshopRepository = workshopRepository;
        _employeeRepository = employeeRepository;
    }

    public async Task<IEnumerable<EmployeeDto.Response>> Handle(GetOwnerEmployeesQuery request, CancellationToken cancellationToken)
    {
        var owner = await _userManager.FindByIdAsync(request.UserId);
        if (owner is null)
        {
            throw new UnauthorizedAccessException();
        }
        
        var workshop = await _workshopRepository.GetWorkshopByOwnerId(owner.Id);
        if (workshop is null)
        {
            throw new ArgumentException("No workshop found");
        }

        var employees = await _employeeRepository.GetAllEmployeesAsync(workshop.WorkshopId);

        return employees.Select(e => new EmployeeDto.Response(e.EmployeeId,
            e.ApplicationUser.FirstName,
            e.ApplicationUser.LastName,
            e.ApplicationUser.Email,
            e.ApplicationUser.PhoneNumber))
            .ToList();
    }
}