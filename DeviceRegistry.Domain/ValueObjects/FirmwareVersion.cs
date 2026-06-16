using EdgePulse.SharedKernel.Primitives;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeviceRegistry.Domain.ValueObjects;

public class FirmwareVersion : ValueObject
{
    public int Major { get; }
    public int Minor { get; }
    public int Patch { get; }


    public FirmwareVersion(int major, int minor, int patch)
    {
        if (major < 0) throw new ArgumentOutOfRangeException("Major cannot be negative");
        Major = major;
        if (minor < 0) throw new ArgumentOutOfRangeException("Major cannot be negative");
        Minor = minor;
        if (patch < 0) throw new ArgumentOutOfRangeException("Major cannot be negative");
        Patch = patch;
    }

    public override string ToString() => $"{Major}.{Minor}.{Patch}";


    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Major;
        yield return Minor;
        yield return Patch;
    }
}
