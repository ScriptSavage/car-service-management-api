using Application.Commands.ApplicationUser.AddNewOwner;
using Application.Commands.ApplicationUser.RegisterNewClient;
using Application.Commands.Employee.CreateNewEmployee;
using Application.Commands.Services.AddServiceToWorkshop;
using Application.Commands.Services.ChangeServicePrice;
using Application.Commands.Services.CreateNewService;
using Application.Commands.Services.DeleteServiceFromWorkshop;
using Application.Commands.Vehicle.CreateVehicle;
using Application.Commands.Workshop.CreateNewWorkshop;
using Application.Commands.Workshop.ModifyWorkshop;
using Application.Queries.ApplicationUser.GetAllUsers;
using Application.Queries.Customers.GetCustomerById;
using Application.Queries.Employees.GetOwnerEmployees;
using Application.Queries.Services.GetAllWorkshopServices;
using Application.Queries.Workshops.GetAllWorkshops;
using Application.Queries.Workshops.GetWorkshop;
using Infrastructure.Database;
using Infrastructure.Entities;
using Infrastructure.Extensions;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Application.Extensions;

public static class ApplicationExtensions
{
    public static void AddApplicationLayer(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddInfrastructure(configuration);

        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.User.RequireUniqueEmail = true;
            })
            .AddRoles<IdentityRole<long>>()
            .AddEntityFrameworkStores<CarServiceContext>();


        services.AddMediatR(typeof(RegisterNewCustomerCommand));
        services.AddMediatR(typeof(CreateVehicleCommand));
        services.AddMediatR(typeof(AddNewOwnerCommand));
        services.AddMediatR(typeof(CreateNewEmployeeCommand));
        services.AddMediatR(typeof(CreateNewWorkshopCommand));
        services.AddMediatR(typeof(ModifyWorkshopCommand));
        services.AddMediatR(typeof(CreateNewServiceCommand));
        services.AddMediatR(typeof(AddServiceToWorkshopCommand));
        services.AddMediatR(typeof(ChangeServicePriceCommand));
        services.AddMediatR(typeof(DeleteServiceFromWorkshopCommand));
        
        services.AddMediatR(typeof(GetAllUserQuery));
        services.AddMediatR(typeof(GetCustomerByIdQuery));
        services.AddMediatR(typeof(GetOwnerEmployeesQuery));
        services.AddMediatR(typeof(GetAllWorkshopServicesQuery));
        services.AddMediatR(typeof(GetAllWorkshopsQuery));
        services.AddMediatR(typeof(GetWorkshopQuery));
    }
        
}