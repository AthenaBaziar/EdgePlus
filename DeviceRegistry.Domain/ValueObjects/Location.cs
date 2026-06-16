using EdgePulse.SharedKernel.Primitives;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeviceRegistry.Domain.ValueObjects;

public class Location : ValueObject
{
    public double Latitude { get; }
    public double Longitude { get; }
    public string Zone { get; }

    public Location(double latitude, double longitude, string zone)
    {
        if (latitude < -90 || latitude > 90) throw new ArgumentException("Latitude cannot be less than -90 or more than 90.");
        Latitude = latitude;
        if (longitude < -180 || longitude > 180) throw new ArgumentException("Longitude cannot be less than -180 or more than 180.");
        Longitude = longitude;
        if (string.IsNullOrWhiteSpace(zone)) throw new ArgumentException("Zone cannot be empty.");
        Zone = zone;

    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Latitude;
        yield return Longitude;
        yield return Zone;
    }
}
