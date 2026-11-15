using Application.Commands.Employee.CreateNewEmployee;
using Application.Dto.ApplicationUser;
using System.Data;
using Infrastructure.Entities;
using Infrastructure.Helpers;
using Infrastructure.Repositories.EmployeeRepo;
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

        var dto = new ApplicationUserDto.RegisterNewUserDto(
            "employee.test", "Jan", "Kowalski", "jan@example.com",
            "Test123!", "Test123!", "123456789");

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
            mockEmployeeRepo.Object);
        
        // Act
        var result = await commandHandler.Handle(
            new CreateNewEmployeeCommand(dto), CancellationToken.None);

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
