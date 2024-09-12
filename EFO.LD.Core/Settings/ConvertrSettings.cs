using EFO.LD.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFO.LD.Core.Settings
{
    public  class ConvertrSettings : IConvertrSettings
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string BaseApiUrl { get; set; }
    }
}
