using Infrastructure.Database;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.WorkshopServiceRepo;

public class WorkshopServiceRepository : IWorkshopServiceRepository
{
    private readonly CarServiceContext _context;
    
    public WorkshopServiceRepository(CarServiceContext context)
    {
        _context = context;
    }
    public async Task AddAsync(WorkshopService entity)
    {
       await _context.WorkshopServices.AddAsync(entity);
    }

    public async Task<IEnumerable<WorkshopService>> GetAllAsync()
    {
        return await _context.WorkshopServices.ToListAsync();
    }

    public Task<WorkshopService?> FindByIdAsync(long id)
    {
        throw new NotImplementedException();
    }

    public async Task<WorkshopService?> GetByIdAsync(long workshopId, long serviceId)
    {
        return await _context.WorkshopServices
            .FindAsync(serviceId, workshopId);
    }

    public void DeleteServiceFromWorkshopAsync(WorkshopService workshopService)
    {
        _context.WorkshopServices.Remove(workshopService);
    }
}