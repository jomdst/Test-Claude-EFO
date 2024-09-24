using System;
using System.Collections.Generic;
using System.Text;

namespace EFO.LD.Core.Models
{
    public class LeadGenFieldsModel
    {
        public string Name { get; set; }
        public bool Required { get; set; }
    }

    public class ProspectoResponseModel
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }
}
