using Application.Dto.Service;
using MediatR;

namespace Application.Commands.Services.AddServiceToWorkshop;

public record AddServiceToWorkshopCommand(string UserId,long ServiceId, WorkshopServiceDto WorkshopServiceDto) : IRequest
{
    
}