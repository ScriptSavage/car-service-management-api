using Infrastructure.Helpers;
using Infrastructure.Repositories.WorkshopRepo;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Commands.Workshop.CreateNewWorkshop;

public class CreateNewWorkshopCommandHandler : IRequestHandler<CreateNewWorkshopCommand,long>
{
    private readonly IWorkshopRepository _workshopRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly UserManager<Infrastructure.Entities.ApplicationUser> _userManager;

    public CreateNewWorkshopCommandHandler(
        IWorkshopRepository workshopRepository,
        IUnitOfWork unitOfWork,
        UserManager<Infrastructure.Entities.ApplicationUser> userManager)
    {
        _workshopRepository = workshopRepository;
        _unitOfWork = unitOfWork;
        _userManager = userManager;
    }

    public async Task<long> Handle(CreateNewWorkshopCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.UserId);
        if (user == null)
        {
            throw new UnauthorizedAccessException();
        }
        
        var ownerWorkshop = await _workshopRepository.GetWorkshopByOwnerId(user.Id);
        if (ownerWorkshop != null)
        {
            throw new ArgumentException("Workshop already exists");
        }

        var userRoles = await _userManager.GetRolesAsync(user);
        foreach (var role in userRoles)
        {
            Console.WriteLine(role);
            if (role != "Owner")
            {
                throw new UnauthorizedAccessException();
            }
        }
        
        var newWorkshop = new Infrastructure.Entities.Workshop
        {
            Name = request.NewWorkshopDto.Name,
            PhoneNumber = request.NewWorkshopDto.PhoneNumber,
            ApplicationUser = user,
            OwnerId = user.Id
        };
        

        user.Workshop = newWorkshop;
        
        await _workshopRepository.AddAsync(newWorkshop);
        await _unitOfWork.SaveChangesAsync();

        return newWorkshop.WorkshopId;
    }
}
