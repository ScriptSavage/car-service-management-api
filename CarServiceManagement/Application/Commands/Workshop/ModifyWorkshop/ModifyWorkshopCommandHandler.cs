using Infrastructure.Helpers;
using Infrastructure.Repositories.WorkshopRepo;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Commands.Workshop.ModifyWorkshop;

public class ModifyWorkshopCommandHandler : IRequestHandler<ModifyWorkshopCommand>
{
    private readonly IWorkshopRepository _workshopRepository;
    private readonly UserManager<Infrastructure.Entities.ApplicationUser> _userManager;
    private readonly IUnitOfWork _unitOfWork;

    public  ModifyWorkshopCommandHandler(IWorkshopRepository workshopRepository, UserManager<Infrastructure.Entities.ApplicationUser> userManager, IUnitOfWork unitOfWork)
    {
        _workshopRepository = workshopRepository;
        _userManager = userManager;
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(ModifyWorkshopCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.UserId);
        if (user == null)
        {
            throw new UnauthorizedAccessException();
        }
        
        var ownerWorkshop = await _workshopRepository.GetWorkshopByOwnerId(user.Id);

        if (ownerWorkshop == null)
        {
            throw new UnauthorizedAccessException();
        }

        var isPhoneNumberAlreadyTaken = await _workshopRepository
            .DoesWorkshopPhoneAlreadyExist(request.NewWorkshopDto.PhoneNumber);

        if (!isPhoneNumberAlreadyTaken && !string.IsNullOrWhiteSpace(request.NewWorkshopDto.PhoneNumber))
        {
            ownerWorkshop.PhoneNumber = request.NewWorkshopDto.PhoneNumber;
        }
        
        var isNameAlreadyTaken  = await _workshopRepository
            .DoesWorkshopNameAlreadyExist(request.NewWorkshopDto.Name);

        if (!isNameAlreadyTaken && !string.IsNullOrWhiteSpace(request.NewWorkshopDto.Name))
        {
            ownerWorkshop.Name = request.NewWorkshopDto.Name;
        }

        await _unitOfWork.SaveChangesAsync();
        return Unit.Value;
    }
}