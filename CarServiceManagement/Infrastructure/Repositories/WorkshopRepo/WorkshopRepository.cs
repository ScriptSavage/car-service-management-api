using Infrastructure.Database;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.WorkshopRepo;

public class WorkshopRepository : IWorkshopRepository
{
    private readonly CarServiceContext _carServiceContext;

    public WorkshopRepository(CarServiceContext carServiceContext)
    {
        _carServiceContext = carServiceContext;
    }

    public async Task AddAsync(Workshop entity) => await _carServiceContext.Workshops.AddAsync(entity);

    public async Task<IEnumerable<Workshop>> GetAllAsync() => await _carServiceContext.Workshops.ToListAsync();

    public async Task<Workshop?> GetByIdAsync(long id) => await _carServiceContext.Workshops.FindAsync(id);

    public async Task<bool> DoesWorkshopPhoneAlreadyExist(string phoneNumber) => await _carServiceContext.Workshops
        .AnyAsync(e => e.PhoneNumber == phoneNumber);

    public async Task<bool> DoesWorkshopNameAlreadyExist(string name) => await _carServiceContext.Workshops
        .AnyAsync(e => e.Name == name);

    public async Task<Workshop?> GetWorkshopByOwnerId(long ownerId) => await _carServiceContext.Workshops
        .FirstOrDefaultAsync(e => e.OwnerId == ownerId);
}