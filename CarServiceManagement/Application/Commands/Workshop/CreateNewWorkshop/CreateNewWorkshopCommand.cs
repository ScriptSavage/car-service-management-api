using Application.Dto.Workshop;
using MediatR;

namespace Application.Commands.Workshop.CreateNewWorkshop;

public record CreateNewWorkshopCommand(string UserId, NewWorkshopDto NewWorkshopDto) : IRequest<long>
{
}