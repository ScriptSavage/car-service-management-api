using Application.Dto.Workshop;
using MediatR;

namespace Application.Commands.Workshop.ModifyWorkshop;

public record ModifyWorkshopCommand(string UserId, NewWorkshopDto NewWorkshopDto) : IRequest
{
}