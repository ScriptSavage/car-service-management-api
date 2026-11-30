namespace Infrastructure.Entities;

public class Employee
{
    public long EmployeeId { get; set; }
    
    public required ApplicationUser ApplicationUser { get; set; }
    public long ApplicationUserId { get; init; }

    public required Workshop Workshop { get; set; }
    public long WorkshopId { get; set; }
    
    public ICollection<Appointment> Appointments { get; set; } = [];
}
