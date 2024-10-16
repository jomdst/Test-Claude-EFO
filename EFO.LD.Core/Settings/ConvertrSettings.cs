using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFO.LD.Core.Interfaces;

namespace EFO.LD.Core.Settings
{
    public class ConvertrSettings : IConvertrSettings
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string BaseApiUrl { get; set; }
    }
}
