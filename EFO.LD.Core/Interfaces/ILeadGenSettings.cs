using System;
using System.Collections.Generic;
using System.Text;

namespace EFO.LD.Core.Interfaces
{
    public interface ILeadGenSettings
    {
        string AuthToken { get; set; }
        string BaseURL { get; set; }

        bool UseRealCID { get; set; }
    }
}
