using Infrastructure.Helpers;
using Infrastructure.Repositories.ServiceRepo;
using Infrastructure.Repositories.WorkshopRepo;
using Infrastructure.Repositories.WorkshopServiceRepo;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Commands.Services.ChangeServicePrice;

public class ChangeServicePriceCommandHandler : IRequestHandler<ChangeServicePriceCommand>
{
    private readonly UserManager<Infrastructure.Entities.ApplicationUser> _userManager;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IWorkshopRepository _workshopRepository;
    private readonly IServiceRepository _serviceRepository;
    private readonly IWorkshopServiceRepository _workshopServiceRepository;

    public ChangeServicePriceCommandHandler(UserManager<Infrastructure.Entities.ApplicationUser> userManager, 
        IUnitOfWork unitOfWork, 
        IWorkshopRepository workshopRepository, 
        IServiceRepository serviceRepository, 
        IWorkshopServiceRepository workshopServiceRepository)
    {
        _userManager = userManager;
        _unitOfWork = unitOfWork;
        _workshopRepository = workshopRepository;
        _serviceRepository = serviceRepository;
        _workshopServiceRepository = workshopServiceRepository;
    }

    public async Task<Unit> Handle(ChangeServicePriceCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.UserId);
        if (user is null)
        {
            throw new UnauthorizedAccessException();
        }
        
        var workshop = await _workshopRepository.GetWorkshopByOwnerId(user.Id);
        if (workshop is null)
        {
            throw new ArgumentException("Workshop not found");
        }
        
        var service = await _serviceRepository.FindByIdAsync(request.ServiceId);
        if (service is null)
        {
            throw new ArgumentException("Service not found");
        }

        var serviceToChange = await _workshopServiceRepository.GetByIdAsync(workshop.WorkshopId, request.ServiceId);

        if (request.ServicePriceDto.NewPrice > 0 && (request.ServicePriceDto.NewPrice != serviceToChange.Price))
        {
            serviceToChange.Price = request.ServicePriceDto.NewPrice;
        }

        await _unitOfWork.SaveChangesAsync();
        return Unit.Value;
    }
}