using Application.Commands.Employee.CreateNewEmployee;
using Application.Dto.ApplicationUser;
using System.Data;
using Infrastructure.Entities;
using Infrastructure.Helpers;
using Infrastructure.Repositories.EmployeeRepo;
using Infrastructure.Repositories.WorkshopRepo;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Storage;
using Moq;

namespace Tests.EmployeeTest.Commands;

public class CreateNewEmployeeCommandTest
{
    [Fact]
    public async Task CreateNewEmployee_ShouldAddNewEmployee()
    {
        // Arrange
        var mockUserStore = new Mock<IUserStore<ApplicationUser>>();
        var mockUserManager = new Mock<UserManager<ApplicationUser>>(
            mockUserStore.Object, null!, null!, null!, null!, null!, null!, null!, null!);
        var mockEmployeeRepo = new Mock<IEmployeeRepository>();
        var mockIUnitOfWork = new Mock<IUnitOfWork>();
        var mockTransaction = new Mock<IDbContextTransaction>();
        var mockWorkshopRepo = new Mock<IWorkshopRepository>();

        var dto = new ApplicationUserDto.RegisterNewUserDto(
            "employee.test", "Jan", "Kowalski", "jan@example.com",
            "Test123!", "Test123!", "123456789");

        var owner = new ApplicationUser
        {
            Id = 2L,
            FirstName = "Owner",
            LastName = "Test"
        };
        var workshop = new Workshop
        {
            WorkshopId = 2L,
            Name = "Test workshop",
            PhoneNumber = "987654321",
            ApplicationUser = owner,
            OwnerId = owner.Id
        };

        mockUserManager
            .Setup(manager => manager.FindByIdAsync("2"))
            .ReturnsAsync(owner);

        mockWorkshopRepo
            .Setup(repository => repository.GetWorkshopByOwnerId(owner.Id))
            .ReturnsAsync(workshop);

        mockIUnitOfWork
            .Setup(unitOfWork => unitOfWork.BeginTransactionAsync(IsolationLevel.Serializable))
            .ReturnsAsync(mockTransaction.Object);

        mockTransaction
            .Setup(transaction => transaction.CommitAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        mockUserManager
            .Setup(manager => manager.CreateAsync(It.IsAny<ApplicationUser>(), dto.Password))
            .Callback<ApplicationUser, string>((user, _) => user.Id = 123L)
            .ReturnsAsync(IdentityResult.Success);

        mockUserManager
            .Setup(manager => manager.AddToRoleAsync(It.IsAny<ApplicationUser>(), "Employee"))
            .ReturnsAsync(IdentityResult.Success);

        Employee? addedEmployee = null;

        mockEmployeeRepo
            .Setup(repository => repository.AddAsync(It.IsAny<Employee>()))
            .Callback<Employee>(employee => addedEmployee = employee)
            .Returns(Task.CompletedTask);

        mockIUnitOfWork
            .Setup(unitOfWork => unitOfWork.SaveChangesAsync())
            .Callback(() =>
            {
                if (addedEmployee is not null)
                {
                    addedEmployee.EmployeeId = 1L;
                }
            })
            .Returns(Task.CompletedTask);

        var commandHandler = new CreateNewEmployeeCommandHandler(
            mockUserManager.Object,
            mockIUnitOfWork.Object,
            mockEmployeeRepo.Object,
            mockWorkshopRepo.Object);
        
        // Act
        var result = await commandHandler.Handle(
            new CreateNewEmployeeCommand("2", dto), CancellationToken.None);

        // Assert
        Assert.Equal(1L, result);
        Assert.NotNull(addedEmployee);
        Assert.Equal(123L, addedEmployee.ApplicationUserId);
        Assert.Equal(123L, addedEmployee.ApplicationUser.Id);
        Assert.Equal(dto.UserName, addedEmployee.ApplicationUser.UserName);
        Assert.Equal(dto.FirstName, addedEmployee.ApplicationUser.FirstName);
        Assert.Equal(dto.LastName, addedEmployee.ApplicationUser.LastName);
        Assert.Equal(dto.Email, addedEmployee.ApplicationUser.Email);
        Assert.Equal(dto.PhoneNumber, addedEmployee.ApplicationUser.PhoneNumber);
        Assert.Same(workshop, addedEmployee.Workshop);
        Assert.Contains(addedEmployee, workshop.Employees);

        mockUserManager.Verify(manager => manager.CreateAsync(
            addedEmployee.ApplicationUser, dto.Password), Times.Once);
        
        mockUserManager.Verify(manager => manager.AddToRoleAsync(
            addedEmployee.ApplicationUser, "Employee"), Times.Once);
        
        mockEmployeeRepo.Verify(repository => repository.AddAsync(addedEmployee), Times.Once);
        
        mockIUnitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(), Times.Once);
        
        mockTransaction.Verify(transaction => transaction.CommitAsync(
            CancellationToken.None), Times.Once);
        mockTransaction.Verify(transaction => transaction.RollbackAsync(
            It.IsAny<CancellationToken>()), Times.Never);
    }
}
