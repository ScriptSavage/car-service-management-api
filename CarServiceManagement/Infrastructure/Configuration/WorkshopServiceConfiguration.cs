using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class WorkshopServiceConfiguration : IEntityTypeConfiguration<WorkshopService>
{
    public void Configure(EntityTypeBuilder<WorkshopService> builder)
    {
        builder.HasKey(e=> new {e.ServiceId, e.WorkshopId});
        
        builder.ToTable("WorkshopServices");
        
        builder.Property(e=>e.Price)
            .HasPrecision(18,2)
            .IsRequired();

        builder.Property(e => e.DurationInMinutes)
            .IsRequired();
        
        builder.HasOne(e=>e.Service)
            .WithMany(e=>e.WorkshopServices)
            .HasForeignKey(e=>e.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(e=>e.Workshop)
            .WithMany(e=>e.WorkshopServices)
            .HasForeignKey(e=>e.WorkshopId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}