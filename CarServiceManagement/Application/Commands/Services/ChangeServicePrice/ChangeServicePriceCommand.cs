using Application.Dto.Service;
using MediatR;

namespace Application.Commands.Services.ChangeServicePrice;

public record ChangeServicePriceCommand(string UserId, long ServiceId, NewServicePriceDto ServicePriceDto) : IRequest
{
}