using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Dto.Base
{
    public class FilterCriteriaDto
    {
        public string Type { get; set; }
        public int FieldCode { get; set; }
        public string Value { get; set; }
        public string Operator { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public IEnumerable<FilterEnumTypeCriteriaDto> EnumValue { get; set; }
    }
}
