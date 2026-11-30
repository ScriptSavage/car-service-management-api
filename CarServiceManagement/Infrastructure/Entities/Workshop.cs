namespace Infrastructure.Entities;

public class Workshop
{
    public long WorkshopId { get; init; }
    public required string Name { get; set; }
    public required string PhoneNumber { get; set; }

    public required ApplicationUser ApplicationUser { get; set; }
    public long OwnerId { get; set; }

    public ICollection<Employee> Employees { get; set; } = [];

    public ICollection<WorkshopService> WorkshopServices { get; set; } = [];
    
    public ICollection<Appointment> Appointments { get; set; } = [];
}