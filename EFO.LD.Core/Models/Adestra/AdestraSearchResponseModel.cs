using EFO.LD.Core.Models.Base;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EFO.LD.Core.Models.Adestra
{
    public class AdestraSearchResponseModel : BaseResponseModel<AdestraSearchResponseDataModel>
    {
        public AdestraSearchResponseModel()
        {
            Data = new AdestraSearchResponseDataModel();
        }

    }
    public class AdestraSearchResponseDataModel
    {
        public IEnumerable<AdestraEventSearchModel> Items { get; set; }
        public int Count { get; set; }
        public bool Success { get; set; } = true;
    }
}
