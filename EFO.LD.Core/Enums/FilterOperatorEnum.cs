using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Enums
{
    public enum FilterOperatorEnum
    {
        None = 0,
        GreaterThan = 1,
        GreaterThanOrEqualTo = 2,
        LessThan = 3,
        LessThanOrEqualTo = 4,
        EqualTo = 5,
        NotEqualTo = 6,
        BeginsWith = 7
    }
}
