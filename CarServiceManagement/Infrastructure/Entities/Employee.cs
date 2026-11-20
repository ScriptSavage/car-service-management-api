namespace Infrastructure.Entities;

public class Employee
{
    public long EmployeeId { get; set; }
    
    public required ApplicationUser ApplicationUser { get; set; }
    public long ApplicationUserId { get; init; }

    public Workshop Workshop { get; set; }
}