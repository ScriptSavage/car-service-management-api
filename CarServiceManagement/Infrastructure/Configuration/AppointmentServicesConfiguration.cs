using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class AppointmentServicesConfiguration : IEntityTypeConfiguration<AppointmentServices>
{
    public void Configure(EntityTypeBuilder<AppointmentServices> builder)
    {
        builder.HasKey(e => new
        {
            e.AppointmentId,
            e.ServiceId
        });

        builder.Property(e => e.PriceAtBooking)
            .IsRequired()
            .HasPrecision(10, 2);

        builder.HasOne(e => e.Appointment)
            .WithMany(e => e.AppointmentServices)
            .HasForeignKey(e => e.AppointmentId);
        
        builder.HasOne(e => e.Service)
            .WithMany(e => e.AppointmentServices)
            .HasForeignKey(e => e.ServiceId);
    }
}