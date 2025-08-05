using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Enums
{
    public enum LeadFileEnum
    {
        Processing = 0,
        ReadyForDownload = 1,
        Downloaded = 2,
        Error = 3
    }
}
