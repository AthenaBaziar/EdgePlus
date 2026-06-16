using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeviceRegistry.Domain.Exceptions;

public class DeviceDomainException : Exception
{
    public DeviceDomainException(string message)
    : base(message) { }
    
}
