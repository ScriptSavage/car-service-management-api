using Application.Dto.Workshop;
using MediatR;

namespace Application.Queries.Workshops.GetWorkshop;

public record GetWorkshopQuery(long WorkshopId) : IRequest<WorkshopDetailsDto>
{
}