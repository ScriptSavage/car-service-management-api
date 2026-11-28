using Application.Exceptions;
using Infrastructure.Helpers;
using Infrastructure.Repositories.WorkshopRepo;
using Infrastructure.Repositories.WorkshopServiceRepo;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Commands.Services.DeleteServiceFromWorkshop;

public class DeleteServiceFromWorkshopCommandHandler : IRequestHandler<DeleteServiceFromWorkshopCommand>
{
    private readonly UserManager<Infrastructure.Entities.ApplicationUser> _userManager;
    private readonly IWorkshopRepository _workshopRepository;
    private readonly IWorkshopServiceRepository  _workshopServiceRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteServiceFromWorkshopCommandHandler(UserManager<Infrastructure.Entities.ApplicationUser> userManager, 
        IWorkshopRepository workshopRepository, 
        IWorkshopServiceRepository workshopServiceRepository, 
        IUnitOfWork unitOfWork)
    {
        _userManager = userManager;
        _workshopRepository = workshopRepository;
        _workshopServiceRepository = workshopServiceRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(DeleteServiceFromWorkshopCommand request, CancellationToken cancellationToken)
    {
        var owner = await _userManager.FindByIdAsync(request.UserId);
        if (owner is null)
        {
            throw new UnauthorizedAccessException();
        }

        var workshop = await _workshopRepository.GetWorkshopByOwnerId(owner.Id);
        if (workshop is null)
        {
            throw new NotFoundException("Workshop not found");
        }
        
        

        var workshopService = await _workshopServiceRepository.GetByIdAsync(workshop.WorkshopId, request.ServiceId);
         _workshopServiceRepository.DeleteServiceFromWorkshopAsync(workshopService);

         await _unitOfWork.SaveChangesAsync();
        return Unit.Value;
    }
}