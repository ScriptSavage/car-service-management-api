using Infrastructure.Entities;

namespace Infrastructure.Repositories.WorkshopRepo;

public interface IWorkshopRepository : IRepository<Workshop>
{
    Task<bool> DoesWorkshopPhoneAlreadyExist(string phoneNumber);
    Task<bool> DoesWorkshopNameAlreadyExist(string name);
    
    Task<Workshop?> GetWorkshopByOwnerId(long ownerId);
}