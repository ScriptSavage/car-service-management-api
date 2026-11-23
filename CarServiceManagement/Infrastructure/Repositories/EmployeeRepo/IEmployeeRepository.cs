using Infrastructure.Entities;

namespace Infrastructure.Repositories.EmployeeRepo;

public interface IEmployeeRepository : IRepository<Employee>
{
    Task<IEnumerable<Employee>> GetAllEmployeesAsync(long workshopId);
}