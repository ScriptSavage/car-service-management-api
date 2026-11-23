using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class WorkshopConfiguration : IEntityTypeConfiguration<Workshop>
{
    public void Configure(EntityTypeBuilder<Workshop> builder)
    {
        builder.ToTable("Workshops");
        
        builder.HasKey(e=>e.WorkshopId);

        builder.Property(e => e.Name)
            .IsRequired()
            .HasColumnName("Name")
            .HasMaxLength(250);
        
        builder.Property(e => e.PhoneNumber)
            .HasColumnName("PhoneNumber")
            .HasMaxLength(250);
        
        builder.HasIndex(e=>e.PhoneNumber).IsUnique();

        builder.HasIndex(e => e.Name).IsUnique();
        
        builder.HasMany(e=>e.Employees)
            .WithOne(e=>e.Workshop)
            .HasForeignKey(e=>e.WorkshopId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
