using DeviceRegistry.Application.Interfaces;
using DeviceRegistry.Domain.Aggregates;
using DeviceRegistry.Domain.ValueObjects;
using MediatR;

namespace DeviceRegistry.Application.Commands.RegisterDevice;

public class RegisterDeviceCommandHandler : IRequestHandler<RegisterDeviceCommand, Guid>
{
    private readonly IDeviceRepository _repository;
    public RegisterDeviceCommandHandler(IDeviceRepository repository)
    {
        _repository = repository;
    }

    public async Task<Guid> Handle(RegisterDeviceCommand command, CancellationToken cancellationToken = default)
    {
        var parts = command.FirmwareVersion.Split('.');
        var firmware = new FirmwareVersion(
            int.Parse(parts[0]),
            int.Parse(parts[1]),
            int.Parse(parts[2]));

        var location = new Location(command.Latitude, command.Longitude, command.Zone);

        var device = Device.Create(command.TenantId, command.Name, location, firmware);

        await _repository.AddAsync(device, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);
        return device.Id.Value;
    }
}
