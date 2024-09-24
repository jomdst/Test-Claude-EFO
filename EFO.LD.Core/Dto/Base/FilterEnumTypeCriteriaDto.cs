using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Dto.Base
{
    public class FilterEnumTypeCriteriaDto
    {
        public string Text { get; set; }
        public string Value { get; set; }
        public bool? IsFiltered { get; set; }
    }

    public enum FilterTypeEnum
    {
        String = 1,
        Number = 2,
        Decimal = 3,
        Date = 4,
        Enum = 5,
        Search = 6,
        Array = 7
    }
}
