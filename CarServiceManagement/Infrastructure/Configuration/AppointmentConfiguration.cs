using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.ToTable("Appointments");

        builder.HasKey(e => e.AppointmentId);
        
        builder.HasOne(e=>e.Customer)
            .WithMany(c=>c.Appointments)
            .HasForeignKey(e=>e.CustomerId)
            .OnDelete(DeleteBehavior.NoAction);
        
        builder.HasOne(e=>e.Vehicle)
            .WithMany(c=>c.Appointments)
            .HasForeignKey(e=>e.VehicleId)
            .OnDelete(DeleteBehavior.NoAction);
        
        builder.HasOne(e=>e.Workshop)
            .WithMany(w=>w.Appointments)
            .HasForeignKey(e=>e.WorkshopId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Property(e => e.AdditionComment)
            .HasMaxLength(250);

        builder.Property(e => e.Description)
            .HasMaxLength(500);

        builder.Property(e => e.TotalPrice)
            .HasPrecision(10, 2);
        
        builder.HasOne(e=>e.Employee)
            .WithMany(e=>e.Appointments)
            .HasForeignKey(e=>e.EmployeeId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}