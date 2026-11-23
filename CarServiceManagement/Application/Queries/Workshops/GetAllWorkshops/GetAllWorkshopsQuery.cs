using Application.Dto.Workshop;
using MediatR;

namespace Application.Queries.Workshops.GetAllWorkshops;

public class GetAllWorkshopsQuery : IRequest<IEnumerable<WorkshopDetailsDto>>
{
    
}