using Application.Dto.Vehicle;
using Application.Queries.Customers.GetCustomerVehicles;
using Infrastructure.Entities;
using Infrastructure.Repositories.CustomerRepo;
using Infrastructure.Repositories.VehicleRepo;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace Tests.CustomerTests.Queries;

public class GetCustomerVehiclesTests
{
    [Fact]
    public async Task GetCustomerVehiclesQueryHandler_ShouldReturnAllVehicles()
    {
        
        var userStoreMock = new Mock<IUserStore<ApplicationUser>>();
        var userManagerMock = new Mock<UserManager<ApplicationUser>>(
            userStoreMock.Object, null, null, null, null, null,null, null, null);

        var mockCustomerRepo = new Mock<ICustomerRepository>();
        var mockVehicleRepo = new Mock<IVehicleRepository>();

        var dumbAppUser = new ApplicationUser
        {
            Id = 1,
            FirstName = "Test1",
            LastName = "Test2"
        };

        var dumbCustomer = new Customer
        {
            CustomerId = 1,
            FirstName = "Customer1",
            LastName = "Customer2",
            ApplicationUserId = dumbAppUser.Id,
        };

        var dumbVehicleList = new List<Vehicle>()
        {
            new Vehicle
            {
                VehicleId = 1,
                Brand = "Brand1",
                Model = "Model1",
                Vin = "Vin1",
                ProductionYear = 2000,
                Customer = dumbCustomer,
                MileAge = 100,
                RegistrationNumber = "RegistrationNumber1",
                Color = "Color1",
            },
            new Vehicle
            {
                VehicleId = 2,
                Brand = "Brand2",
                Vin = "Vin2",
                Model = "Model2",
                ProductionYear = 2001,
                Customer = dumbCustomer,
                MileAge = 200,
                RegistrationNumber = "RegistrationNumber2",
                Color = "Color2",
            }
        };

        userManagerMock
            .Setup(e=>e.FindByIdAsync(It.IsAny<string>()))
            .ReturnsAsync(dumbAppUser);

        mockCustomerRepo
            .Setup(e => e.FindCustomerByApplicationUserId(It.IsAny<long>()))
            .ReturnsAsync(dumbCustomer);

        mockVehicleRepo
            .Setup(e => e.GetVehiclesByCustomerIdAsync(It.IsAny<long>()))
            .ReturnsAsync(dumbVehicleList);
        
        
        var handler = new GetCustomerVehiclesQueryHandler(
            userManagerMock.Object, 
            mockCustomerRepo.Object, 
            mockVehicleRepo.Object);

       var result = await handler.Handle(new GetCustomerVehiclesQuery(It.IsAny<string>()),CancellationToken.None);

       var expectedList = new List<VehicleDto.Response>()
       {
           new(1,"Brand1","Model1",2000,"Vin1","RegistrationNumber1","Color1",100),
           new(2,"Brand2","Model2",2001,"Vin2","RegistrationNumber2","Color2",200)
       };
           
       Assert.NotNull(result);
       Assert.Equal(result, expectedList);
       
       
       userManagerMock.Verify(e=>e.FindByIdAsync(It.IsAny<string>()), Times.Once);
       mockCustomerRepo.Verify(e => e.FindCustomerByApplicationUserId(It.IsAny<long>()), Times.Once);
       mockVehicleRepo.Verify(e => e.GetVehiclesByCustomerIdAsync(It.IsAny<long>()), Times.Once);
    }
}