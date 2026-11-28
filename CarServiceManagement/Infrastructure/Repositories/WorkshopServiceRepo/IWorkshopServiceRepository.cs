using Infrastructure.Entities;

namespace Infrastructure.Repositories.WorkshopServiceRepo;

public interface IWorkshopServiceRepository : IRepository<WorkshopService>
{
    public Task<WorkshopService?> GetByIdAsync(long workshopId, long serviceId);
    
    public void DeleteServiceFromWorkshopAsync(WorkshopService workshopService);
}