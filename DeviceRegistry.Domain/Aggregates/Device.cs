using DeviceRegistry.Domain.Enums;
using DeviceRegistry.Domain.Events;
using DeviceRegistry.Domain.ValueObjects;
using EdgePulse.SharedKernel.Primitives;

namespace DeviceRegistry.Domain.Aggregates;

public class Device : AggregateRoot<DeviceId>
{
    public Guid TenantId { get; private set; }
    public string Name { get; private set; }
    public DeviceStatus Status { get; private set; } 
    public Location Location { get; private set; }
    public FirmwareVersion FirmwareVersion { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Device() { }
    public static Device Create(
        Guid tenantId,
        string name,
        Location location,
        FirmwareVersion firmwareVersion)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name cannot be empty.");
        if (location == null) throw new ArgumentNullException(nameof(location));
        if (firmwareVersion == null) throw new ArgumentNullException(nameof(firmwareVersion));

        var device = new Device
        {
            Id = DeviceId.CreateNew(),
            TenantId = tenantId,
            Name = name,
            Status = DeviceStatus.Pending,
            Location = location,
            FirmwareVersion = firmwareVersion,
            CreatedAt = DateTime.UtcNow

        };

        device.RaiseDomainEvent(new DeviceRegisteredEvent(device));
        return device;
    }
}
