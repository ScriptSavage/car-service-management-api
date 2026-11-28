using Infrastructure.Entities;
using Infrastructure.Helpers;
using Infrastructure.Repositories.ServiceRepo;
using Infrastructure.Repositories.WorkshopRepo;
using Infrastructure.Repositories.WorkshopServiceRepo;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Commands.Services.AddServiceToWorkshop;

public class AddServiceToWorkshopCommandHandler : IRequestHandler<AddServiceToWorkshopCommand>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IWorkshopRepository _workshopRepository;
    private readonly IServiceRepository _serviceRepository;
    private readonly IWorkshopServiceRepository _workshopServiceRepository;
    private readonly UserManager<Infrastructure.Entities.ApplicationUser> _userManager;

    public AddServiceToWorkshopCommandHandler(IUnitOfWork unitOfWork, 
        IWorkshopRepository workshopRepository, IServiceRepository serviceRepository, 
        IWorkshopServiceRepository workshopServiceRepository,
        UserManager<Infrastructure.Entities.ApplicationUser> userManager)
    {
        _unitOfWork = unitOfWork;
        _workshopRepository = workshopRepository;
        _serviceRepository = serviceRepository;
        _workshopServiceRepository = workshopServiceRepository;
        _userManager = userManager;
    }

    public async Task<Unit> Handle(AddServiceToWorkshopCommand request, CancellationToken cancellationToken)
    {
        var applicationUser = await _userManager.FindByIdAsync(request.UserId);
        if (applicationUser is null)
        {
            throw new UnauthorizedAccessException();
        }
        
        var workShop = await _workshopRepository.GetWorkshopByOwnerId(applicationUser.Id);

        if (workShop is null)
        {
            throw new ApplicationException("Workshop not found");
        }

        var service = await _serviceRepository.FindByIdAsync(request.ServiceId);

        if (service is null)
        {
            throw new ApplicationException("Service not found");
        }

        var workshopService = new WorkshopService
        {
            Workshop = workShop,
            Service = service,
            Price = request.WorkshopServiceDto.Price,
            DurationInMinutes = request.WorkshopServiceDto.DurationInMinutes
        };

        await _workshopServiceRepository.AddAsync(workshopService);

        await _unitOfWork.SaveChangesAsync();
        return Unit.Value;
    }
}