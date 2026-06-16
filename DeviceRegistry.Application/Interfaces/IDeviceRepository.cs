using DeviceRegistry.Domain.Aggregates;
using DeviceRegistry.Domain.ValueObjects;

namespace DeviceRegistry.Application.Interfaces;

public interface IDeviceRepository
{
    Task<Device?> GetByIdAsync(DeviceId id,CancellationToken cancellationToken);
    Task AddAsync(Device device, CancellationToken cancellationToken);
    Task UpdateAsync(Device device, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);

}
