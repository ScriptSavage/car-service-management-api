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

    public async Task<Employee?> GetByIdAsync(long id)
    {
        return await _context.Employees.FindAsync(id);
    }
}