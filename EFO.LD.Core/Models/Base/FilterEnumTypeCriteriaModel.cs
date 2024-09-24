using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.Base
{
    public class FilterEnumTypeCriteriaModel
    {
        public string Text { get; set; }
        public string Value { get; set; }
        public bool? IsFiltered { get; set; }
    }
}
