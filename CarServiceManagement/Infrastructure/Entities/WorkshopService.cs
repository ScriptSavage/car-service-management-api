namespace Infrastructure.Entities;

public class WorkshopService
{
    public required Workshop Workshop { get; set; }
    public long WorkshopId { get; set; }

    public required Service Service { get; set; }
    public long ServiceId { get; set; }

    public decimal Price { get; set; }
    public int? DurationInMinutes { get; set; }
}

