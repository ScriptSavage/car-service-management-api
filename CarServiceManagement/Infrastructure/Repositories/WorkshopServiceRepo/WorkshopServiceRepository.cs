using Infrastructure.Database;
using Infrastructure.Entities;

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

    public Task<IEnumerable<WorkshopService>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public Task<WorkshopService?> GetByIdAsync(long id)
    {
        throw new NotImplementedException();
    }
}