namespace Infrastructure.Entities;

public class Service
{
    public long ServiceId { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    
    public ICollection<WorkshopService> WorkshopServices { get; set; } = [];
    
    public ICollection<AppointmentServices> AppointmentServices { get; set; } = [];
}