using DeviceRegistry.Application.Commands.RegisterDevice;
using DeviceRegistry.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DeviceRegistry.API.Controllers;

[Route("api/devices")]
[ApiController]
public class DeviceController : ControllerBase
{
    private readonly ISender _sender;
    public DeviceController(ISender sender)
    {
        
        _sender = sender;
    }

    /// <summary>
    /// Register a new device
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Guid>> RegisterDevice(
        [FromBody] RegisterDeviceCommand command,
        CancellationToken cancellationToken)
    {
        var deviceId = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(RegisterDevice), new { id = deviceId }, deviceId);


    }
}
