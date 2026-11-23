using Application.Dto.Workshop;
using MediatR;

namespace Application.Queries.Services.GetAllWorkshopServices;

public record GetAllWorkshopServicesQuery(long WorkshopId) : IRequest<IEnumerable<WorkshopServicesDto>>
{
}