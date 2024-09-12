using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class BoolResponseModel : BaseResponseModel<BoolResponseDataModel>
    {
        public BoolResponseModel()
        {
            Data = new BoolResponseDataModel();
        }
    }
    public class BoolResponseDataModel
    {
        public bool Success { get; set; } = true;
    }

    public class StringResponseModel : BaseResponseModel<StringResponseDataModel>
    {
        public StringResponseModel()
        {
            Data = new StringResponseDataModel();
        }
    }
    public class StringResponseDataModel
    {
        public string Result { get; set; }
        public bool Success { get; set; } = true;
    }
}
