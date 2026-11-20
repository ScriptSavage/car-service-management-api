using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class ServiceConfiguration : IEntityTypeConfiguration<Service>
{
    public void Configure(EntityTypeBuilder<Service> builder)
    {
        builder.HasKey(s => s.ServiceId);
        
        builder.ToTable("Services");
        
        builder.Property(e=>e.Name)
            .HasMaxLength(250)
            .IsRequired();

        builder.Property(e => e.Description)
            .IsRequired();
    }
}