using Application.Dto.Workshop;
using Application.Queries.Workshops.GetAllWorkshops;
using Infrastructure.Entities;
using Infrastructure.Repositories.WorkshopRepo;
using Moq;

namespace Tests.WorkshopsTests.Queries;

public class GetAllWorkshopsQueryTests
{
    
    [Fact]
    public async Task GetAllWorkshops_ShouldReturnWorkshops()
    {
        
        var mockWorkshopRepo = new Mock<IWorkshopRepository>();
        

        var workShopsList = new[]
        {
            new Workshop
            {
                Name = "workshopName1",
                PhoneNumber = "123456789",
                ApplicationUser = new ApplicationUser
                {
                    FirstName = "ownerFirstName1",
                    LastName = "ownerLastName1"
                }
            },
            new Workshop
            {
                Name = "workshopName2",
                PhoneNumber = "999888777",
                ApplicationUser = new ApplicationUser
                {
                    FirstName = "ownerFirstName2",
                    LastName = "ownerLastName2"
                }
            }
        };
        
        var expected = new List<WorkshopDetailsDto>()
        {
            new WorkshopDetailsDto("ownerFirstName1", "ownerLastName1", "workshopName1", "123456789"),
            new WorkshopDetailsDto("ownerFirstName2", "ownerLastName2", "workshopName2", "999888777")
        };
        
        mockWorkshopRepo
            .Setup(e => e.GetWorkshopsDetails())
            .ReturnsAsync(workShopsList);


        var queryHandler = new GetAllWorkshopsQueryHandler(mockWorkshopRepo.Object);

        var result = await queryHandler.Handle(new GetAllWorkshopsQuery(),CancellationToken.None);

        Assert.Equal(expected,result);
        
        Assert.Equal(expected.Count(), result.Count());
        Assert.NotNull(result);
        
        mockWorkshopRepo
            .Verify(e=>e.GetWorkshopsDetails(), Times.Once);
    }
}