using System;
using System.Collections.Generic;
using System.Text;

namespace EFO.LD.Core.Interfaces
{        
    //TODO: Join other settings
    public interface IConvertrSettings
    {
        string Username { get; set; }
        string Password { get; set; }
        string BaseApiUrl { get; set; }
    }
}
