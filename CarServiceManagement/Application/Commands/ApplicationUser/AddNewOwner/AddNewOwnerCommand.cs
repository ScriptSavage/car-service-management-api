using Application.Dto.ApplicationUser;
using MediatR;

namespace Application.Commands.ApplicationUser.AddNewOwner;

public record AddNewOwnerCommand(ApplicationUserDto.RegisterNewUserDto NewOwnerDto) : IRequest<long>
{
}