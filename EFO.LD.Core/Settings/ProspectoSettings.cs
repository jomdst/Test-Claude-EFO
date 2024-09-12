using EFO.LD.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFO.LD.Core.Settings
{
    // TODO: check if ProspectoSettings will really inherit from ILeadGenSettings
    public class ProspectoSettings : ILeadGenSettings
    {
        public string BaseURL{ get; set; }
        public string AccessToken { get; set; }
        public string FieldsURL { get; set; }
        public string LeadsURL { get; set; }
        public string AuthToken { get; set; }
        public bool UseRealCID { get; set; }
    }
}
