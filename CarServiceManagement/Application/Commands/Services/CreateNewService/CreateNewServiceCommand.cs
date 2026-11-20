using Application.Dto.Service;
using MediatR;

namespace Application.Commands.Services.CreateNewService;

public record CreateNewServiceCommand(NewServiceDto NewServiceDto) : IRequest<long>
{
    
}