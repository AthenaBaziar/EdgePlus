using FluentValidation;

namespace DeviceRegistry.Application.Commands.RegisterDevice;

public class RegisterDeviceCommandValidator : AbstractValidator<RegisterDeviceCommand>
{
    public RegisterDeviceCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name cannot be empty");

        RuleFor(x => x.TenantId)
            .NotEmpty().WithMessage("TenantId cannot be empty");

        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90,90).WithMessage("Latitude should be between -90 and 90");

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180, 180).WithMessage("Longitude should be between -180 and 180");

        RuleFor(x => x.Zone)
            .NotEmpty().WithMessage("Zone cannot be empty");

        RuleFor(x => x.FirmwareVersion)
            .NotEmpty().WithMessage("FirmwareVersion cannot be empty")
            .Matches(@"^\d+\.\d+\.\d+$").WithMessage("FirmwareVersion must be in format '1.0.0'");
    }
}
