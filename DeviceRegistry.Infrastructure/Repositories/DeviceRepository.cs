using DeviceRegistry.Application.Interfaces;
using DeviceRegistry.Domain.Aggregates;
using DeviceRegistry.Domain.ValueObjects;
using DeviceRegistry.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DeviceRegistry.Infrastructure.Repositories;

public class DeviceRepository : IDeviceRepository
{
    private readonly AppDbContext _context;

    public DeviceRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task AddAsync(Device device, CancellationToken cancellationToken = default)
    {
        await _context.Devices.AddAsync(device, cancellationToken);

    }

    public async Task<Device?> GetByIdAsync(DeviceId id, CancellationToken cancellationToken = default)
    {
        return await _context.Devices
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }

    public Task UpdateAsync(Device device, CancellationToken cancellationToken = default)
    {
        _context.Devices.Update(device);
        return Task.CompletedTask;
    }
}
