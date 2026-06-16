using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeviceRegistry.Application.Commands.RegisterDevice;

public record RegisterDeviceCommand : IRequest<Guid>
{
    public Guid TenantId { get; init; }
    public string Name { get; init; } = string.Empty;
    public double Latitude { get; init; }
    public double Longitude { get; init; }
    public string Zone { get; init; } = string.Empty;
    public string FirmwareVersion { get; init; } = string.Empty;
}
