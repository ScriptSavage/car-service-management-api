using Infrastructure.Database;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.EmployeeRepo;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly CarServiceContext  _context;

    public EmployeeRepository(CarServiceContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Employee entity)
    {
        await _context.Employees.AddAsync(entity);
    }

    public async Task<IEnumerable<Employee>> GetAllAsync()
    {
        return await _context.Employees.ToListAsync();
    }

    public async Task<Employee?> FindByIdAsync(long id)
    {
        return await _context.Employees.FindAsync(id);
    }

    public async Task<IEnumerable<Employee>> GetAllEmployeesAsync(long workshopId)
    {
        return await _context.Employees
            .Include(e=>e.ApplicationUser)
            .Where(e=>e.WorkshopId == workshopId)
            .ToListAsync();
    }
}
