using Application.Dto.Workshop;
using Application.Exceptions;
using Infrastructure.Repositories.ApplicationUserRepo;
using Infrastructure.Repositories.WorkshopRepo;
using MediatR;

namespace Application.Queries.Workshops.GetWorkshop;

public class GetWorkshopQueryHandler : IRequestHandler<GetWorkshopQuery,WorkshopDetailsDto>
{
    private readonly IWorkshopRepository _workshopRepository;
    private readonly IApplicationUserRepository _userRepository;

    public GetWorkshopQueryHandler(IWorkshopRepository workshopRepository, IApplicationUserRepository userRepository)
    {
        _workshopRepository = workshopRepository;
        _userRepository = userRepository;
    }

    public async Task<WorkshopDetailsDto> Handle(GetWorkshopQuery request, CancellationToken cancellationToken)
    {
        var workshop = await _workshopRepository.FindByIdAsync(request.WorkshopId);
        
        if (workshop is null)
        {
            throw new NotFoundException("Workshop not found");
        }
        
        var owner = await _userRepository.FindUserById(workshop.OwnerId);
        
        
        return new WorkshopDetailsDto(owner.FirstName,
            owner.LastName,
            workshop.Name,
            workshop.PhoneNumber);
    }
}