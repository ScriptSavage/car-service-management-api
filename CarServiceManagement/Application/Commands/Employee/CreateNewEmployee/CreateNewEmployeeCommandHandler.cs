using Application.Dto.ApplicationUser;
using Infrastructure.Helpers;
using Infrastructure.Repositories.EmployeeRepo;
using Infrastructure.Repositories.WorkshopRepo;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Commands.Employee.CreateNewEmployee;

public class CreateNewEmployeeCommandHandler : IRequestHandler<CreateNewEmployeeCommand,long>
{
    private readonly UserManager<Infrastructure.Entities.ApplicationUser> _userManager;
    private readonly IUnitOfWork  _unitOfWork;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IWorkshopRepository _workshopRepository;
    
    

    public CreateNewEmployeeCommandHandler(UserManager<Infrastructure.Entities.ApplicationUser> userManager, 
        IUnitOfWork unitOfWork,
        IEmployeeRepository employeeRepository,
        IWorkshopRepository workshopRepository)
    {
        _userManager = userManager;
        _unitOfWork = unitOfWork;
        _employeeRepository = employeeRepository;
        _workshopRepository = workshopRepository;
    }

    public async Task<long> Handle(CreateNewEmployeeCommand request, CancellationToken cancellationToken)
    {
        var owner = await _userManager.FindByIdAsync(request.OwnerId);

        var ownerWorkshop = await _workshopRepository.GetWorkshopByOwnerId(owner.Id);

        if (ownerWorkshop == null)
        {
            throw new ArgumentException("No Workshops found");
        }


        await using var transaction = await _unitOfWork.BeginTransactionAsync();
        try
        {
            
            var newAppUser = new Infrastructure.Entities.ApplicationUser
            {
                UserName = request.NewEmployee.UserName,
                FirstName = request.NewEmployee.FirstName,
                LastName = request.NewEmployee.LastName,
                Email = request.NewEmployee.Email,
                PhoneNumber = request.NewEmployee.PhoneNumber,
            };


            if (request.NewEmployee.Password != request.NewEmployee.ConfirmPassword)
            {
                throw new ArgumentException("Passwords do not match");
            }
            
            var createUserResult = await _userManager.CreateAsync(newAppUser, request.NewEmployee.Password);
        
            if (!createUserResult.Succeeded)
            {
                createUserResult.Errors.ToList().ForEach(error => Console.WriteLine(error.Description));
            }

            var addToRoleAsyncResult = await _userManager.AddToRoleAsync(newAppUser, "Employee");

            if (!addToRoleAsyncResult.Succeeded)
            {
                addToRoleAsyncResult.Errors.ToList().ForEach(error => Console.WriteLine(error.Description));
            }

            var newEmployee = new Infrastructure.Entities.Employee
            {
                ApplicationUserId = newAppUser.Id,
                ApplicationUser = newAppUser,
                Workshop = ownerWorkshop
            };
            
            ownerWorkshop.Employees.Add(newEmployee);
            
            await _employeeRepository.AddAsync(newEmployee);
            await _unitOfWork.SaveChangesAsync();
            await transaction.CommitAsync(cancellationToken);
            return newEmployee.EmployeeId;
        }
        catch (Exception e)
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
        
    }
}