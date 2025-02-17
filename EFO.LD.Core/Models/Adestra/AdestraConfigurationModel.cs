using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.Adestra
{
    public class AdestraConfigurationModel : BaseTrackedModel
    {
        public int PageSize { get; set; }
        public int PageResult { get; set; }
        public string JsonResult { get; set; }
    }

    public class AdestraConfigurationResponseModel : BaseResponseModel<AdestraConfigurationResponseDataModel>
    {
        public AdestraConfigurationResponseModel()
        {
            Data = new AdestraConfigurationResponseDataModel();
        }
    }
    public class AdestraConfigurationResponseDataModel
    {
        public AdestraConfigurationModel Items { get; set; }
        public bool Success { get; set; } = true;
    }
}
