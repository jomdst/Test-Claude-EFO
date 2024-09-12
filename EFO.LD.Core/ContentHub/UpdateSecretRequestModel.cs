using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.ContentHub
{
    public class UpdateSecretRequestModel
    {
        public string Name { get; set; }
        public string Value { get; set; }
    }

    public class GetSecretRequestModel
    { 
        public string Name { get; set; }
    }
}
