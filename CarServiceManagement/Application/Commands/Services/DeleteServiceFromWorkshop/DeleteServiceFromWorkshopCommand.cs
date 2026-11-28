using MediatR;

namespace Application.Commands.Services.DeleteServiceFromWorkshop;

public record DeleteServiceFromWorkshopCommand(string UserId, long ServiceId) : IRequest
{
}