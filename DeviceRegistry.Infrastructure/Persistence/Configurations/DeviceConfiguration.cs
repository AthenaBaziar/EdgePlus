using DeviceRegistry.Domain.Aggregates;
using DeviceRegistry.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeviceRegistry.Infrastructure.Persistence.Configurations;

public class DeviceConfiguration : IEntityTypeConfiguration<Device>
{
    public void Configure(EntityTypeBuilder<Device> builder)
    {
        builder.ToTable("Devices");

        //Configure column "Id", convert DeviceId to Guid
        builder.HasKey(d => d.Id);

        builder.Property(d => d.Id)
            .HasColumnName("Id")
            .ValueGeneratedNever()
            .HasConversion(
                id => id.Value,        // DeviceId → Guid (to DB)
                value => new DeviceId(value)); // Guid → DeviceId (from DB)

        builder.Property(d => d.Name)
            .HasColumnName("Name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(d => d.TenantId)
            .HasColumnName("TenantId")
            .IsRequired();

        builder.Property(d => d.Status)
            .HasColumnName("Status")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(d => d.CreatedAt)
            .HasColumnName("CreatedAt")
            .IsRequired();

        // Location → 3 columns in Devices table
        builder.OwnsOne(d => d.Location, location =>
        {
            location.Property(l => l.Latitude).HasColumnName("Latitude").IsRequired();
            location.Property(l => l.Longitude).HasColumnName("Longitude").IsRequired();
            location.Property(l => l.Zone).HasColumnName("Zone").HasMaxLength(100).IsRequired();
        });

        // FirmwareVersion  → 3 columns in Devices table
        builder.OwnsOne(d => d.FirmwareVersion, firmwareVersion =>
        {
            firmwareVersion.Property(l => l.Major).HasColumnName("Major").IsRequired();
            firmwareVersion.Property(l => l.Minor).HasColumnName("Minor").IsRequired();
            firmwareVersion.Property(l => l.Patch).HasColumnName("Patch").IsRequired();
        });

    }
}
