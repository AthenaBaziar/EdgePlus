using EdgePulse.SharedKernel.Primitives;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeviceRegistry.Domain.ValueObjects;

public class DeviceId : ValueObject
{
    public Guid Value { get; }

    public DeviceId(Guid value)
    {
        if (value == Guid.Empty) throw new ArgumentException("DeviceId cannot be empty");
        Value = value;
    }

    // Factory method — hides Guid.NewGuid() detail from callers
    public static DeviceId CreateNew() => new(Guid.NewGuid());

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value; // equality = compare Value only
    }
}
