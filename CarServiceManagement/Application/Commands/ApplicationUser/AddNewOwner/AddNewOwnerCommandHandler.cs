using System.Data;
using Application.Dto.ApplicationUser;
using Infrastructure.Helpers;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Commands.ApplicationUser.AddNewOwner;

public class AddNewOwnerCommandHandler : IRequestHandler<AddNewOwnerCommand,long>
{
    private readonly IUnitOfWork  _unitOfWork;
    private readonly UserManager<Infrastructure.Entities.ApplicationUser>  _userManager;

    public AddNewOwnerCommandHandler(IUnitOfWork unitOfWork, UserManager<Infrastructure.Entities.ApplicationUser> userManager)
    {
        _unitOfWork = unitOfWork;
        _userManager = userManager;
    }

    public async Task<long> Handle(AddNewOwnerCommand request, CancellationToken cancellationToken)
    {

       var transaction = await _unitOfWork.BeginTransactionAsync();

       try
       {
           var newOwner = new Infrastructure.Entities.ApplicationUser
           {
               UserName = request.NewOwnerDto.UserName,
               FirstName = request.NewOwnerDto.FirstName,
               LastName = request.NewOwnerDto.LastName,
               Email = request.NewOwnerDto.Email,
               PhoneNumber = request.NewOwnerDto.PhoneNumber,
           };


           if (request.NewOwnerDto.Password != request.NewOwnerDto.ConfirmPassword)
           {
               throw new ArgumentException("Passwords do not match");
           }

           var createOwnerResult = await _userManager.CreateAsync(newOwner, request.NewOwnerDto.Password);
           if (!createOwnerResult.Succeeded)
           {
               createOwnerResult.Errors.ToList().ForEach(error => Console.WriteLine(error.Description));
           }

           var addToRoleResult = await _userManager.AddToRoleAsync(newOwner, "Owner");

           if (!addToRoleResult.Succeeded)
           {
               addToRoleResult.Errors.ToList().ForEach(error => Console.WriteLine(error.Description));
           }

           await transaction.CommitAsync(cancellationToken);
           await _unitOfWork.SaveChangesAsync();
           return newOwner.Id;
       }
       catch (Exception e)
       {
           await transaction.RollbackAsync(CancellationToken.None);
           Console.WriteLine(e.Message);
           throw;
       }
    }
}