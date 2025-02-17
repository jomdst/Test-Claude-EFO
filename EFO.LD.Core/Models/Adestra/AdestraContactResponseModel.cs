using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EFO.LD.Core.Models.Adestra
{
    public class AdestraContactResponseModel : BaseResponseModel<AdestraContactResponseDataModel>
    {
        public AdestraContactResponseModel()
        {
            Data = new AdestraContactResponseDataModel();
        }
    }
    public class AdestraContactResponseDataModel
    {
        public AdestraContactModel Items { get; set; }
        public bool Success { get; set; } = true;
    }
}
