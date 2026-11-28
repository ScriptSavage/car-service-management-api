using Application.Dto.Service;
using Application.Dto.Workshop;
using Application.Exceptions;
using Infrastructure.Repositories.WorkshopRepo;
using MediatR;

namespace Application.Queries.Services.GetAllWorkshopServices;

public class GetAllWorkshopServicesQueryHandler : IRequestHandler<GetAllWorkshopServicesQuery,IEnumerable<WorkshopServicesDto>>
{
    private readonly IWorkshopRepository _workshopRepository;
    

    public GetAllWorkshopServicesQueryHandler(IWorkshopRepository workshopRepository)
    {
        _workshopRepository = workshopRepository;
    }

    public async Task<IEnumerable<WorkshopServicesDto>> Handle(GetAllWorkshopServicesQuery request, CancellationToken cancellationToken)
    {
        var workshop = await _workshopRepository.FindByIdAsync(request.WorkshopId);
        if (workshop is null)
        {
            throw new NotFoundException("Workshop does not exists");
        }

        var data = await _workshopRepository.GetWorkshopServices(request.WorkshopId);

        return data.Select(e => new WorkshopServicesDto(e.Name, 
            e.PhoneNumber, 
            e.WorkshopServices.Select(r=> new ServiceBaseResponseDto(r.Service.Name,
                r.Service.Description,
                r.Price,
                r.DurationInMinutes))))
            .ToList();
    }
}