using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EdgePulse.SharedKernel.Primitives;

public abstract class DomainEvent
{
    public Guid Id { get;} = Guid.NewGuid();
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
