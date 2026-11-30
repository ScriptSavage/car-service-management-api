namespace Infrastructure.Entities;

public class Appointment
{
    public long AppointmentId { get; init; }
    
   
    public Customer Customer { get; set; } = null!;
    public long CustomerId { get; set; }

   
    public Vehicle? Vehicle { get; set; }
    public long VehicleId { get; set; }

    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

    public Decimal TotalPrice { get; set; }
    
    public Workshop Workshop { get; set; } = null!;
    public long WorkshopId { get; set; }

    public string? AdditionComment { get; set; }

    public string? Description { get; set; }

    public DateTime? CanceledAt { get; set; }

    public Status AppointmentStatus { get; set; } =  Status.Pending;
    
    public Employee? Employee { get; set; }
    public long EmployeeId { get; set; }


    public ICollection<AppointmentServices> AppointmentServices { get; set; } = [];
}


public enum Status
{
    Pending,
    Accepted,
    Rejected,
    InService,
    Cancelled,
    Completed,
    NoShow
}