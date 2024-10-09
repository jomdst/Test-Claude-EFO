using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface IConvertrSettings
    {
        string Username { get; set; }
        string Password { get; set; }
        string BaseApiUrl { get; set; }
    }
}
