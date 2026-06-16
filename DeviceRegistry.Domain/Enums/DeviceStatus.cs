using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeviceRegistry.Domain.Enums;

public enum DeviceStatus
{
    Pending,
    Active,
    Suspended,
    Decommissioned
}
