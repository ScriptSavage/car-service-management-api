using Infrastructure.Entities;
using Infrastructure.Helpers;
using Infrastructure.Repositories.ServiceRepo;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Commands.Services.CreateNewService;

public class CreateNewServiceCommandHandler : IRequestHandler<CreateNewServiceCommand,long>
{
    private readonly IServiceRepository _serviceRepository;
    private readonly UserManager<Infrastructure.Entities.ApplicationUser> _userManager;
    private readonly IUnitOfWork _unitOfWork;

    public CreateNewServiceCommandHandler(IServiceRepository serviceRepository,
        UserManager<Infrastructure.Entities.ApplicationUser> userManager, 
        IUnitOfWork unitOfWork)
    {
        _serviceRepository = serviceRepository;
        _userManager = userManager;
        _unitOfWork = unitOfWork;
    }

    public async Task<long> Handle(CreateNewServiceCommand request, CancellationToken cancellationToken)
    {
        var newService = new Service
        {
            Name = request.NewServiceDto.Name,
            Description = request.NewServiceDto.Description
        };
        
        await _serviceRepository.AddAsync(newService);
        await _unitOfWork.SaveChangesAsync();
        return newService.ServiceId;
    }
}