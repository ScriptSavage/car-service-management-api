using Application.Dto.Workshop;
using Infrastructure.Repositories.WorkshopRepo;
using MediatR;

namespace Application.Queries.Workshops.GetAllWorkshops;

public class GetAllWorkshopsQueryHandler : IRequestHandler<GetAllWorkshopsQuery,IEnumerable<WorkshopDetailsDto>>
{
    private readonly IWorkshopRepository _workshopRepository;

    public GetAllWorkshopsQueryHandler(IWorkshopRepository workshopRepository)
    {
        _workshopRepository = workshopRepository;
    }

    public async Task<IEnumerable<WorkshopDetailsDto>> Handle(GetAllWorkshopsQuery request, CancellationToken cancellationToken)
    {
        var workshopDetails = await _workshopRepository.GetWorkshopsDetails();

        return workshopDetails.Select(e => new WorkshopDetailsDto(
            e.ApplicationUser.FirstName, 
            e.ApplicationUser.LastName,
            e.Name, 
            e.PhoneNumber));
    }
}