using Infrastructure.Database;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.ServiceRepo;

public class ServiceRepository : IServiceRepository
{
    private readonly CarServiceContext _context;
    
    public ServiceRepository(CarServiceContext context)
    {
        _context = context;
    }
    public async Task AddAsync(Service entity)
    {
        await _context.Services.AddAsync(entity);
    }

    public async Task<IEnumerable<Service>> GetAllAsync()
    {
        return await _context.Services.ToListAsync();
    }

    public async Task<Service?> FindByIdAsync(long id)
    {
        return await _context.Services.FindAsync(id);
    }
}