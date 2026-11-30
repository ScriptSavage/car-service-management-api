namespace Infrastructure.Entities;

public class AppointmentServices
{
    public Appointment Appointment { get; set; } = null!;
    public long AppointmentId { get; set; }

    public Service Service { get; set; } = null!;
    public long ServiceId { get; set; }

    public decimal PriceAtBooking { get; set; }
}