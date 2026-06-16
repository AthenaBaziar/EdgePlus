using DeviceRegistry.Domain.Aggregates;
using DeviceRegistry.Domain.ValueObjects;
using EdgePulse.SharedKernel.Primitives;

namespace DeviceRegistry.Domain.Events;

public class DeviceRegisteredEvent : DomainEvent
{
    public DeviceId DeviceId { get; }
    public Guid TenantId { get; }
    public string Name { get; }
    public DeviceRegisteredEvent(Device device)
    {
        DeviceId = device.Id;
        TenantId = device.TenantId;
        Name = device.Name;
    }
}
