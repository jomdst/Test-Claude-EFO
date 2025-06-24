using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.UploadedConvertr
{
    public class UploadedConvertrFileListResponseModel : BaseResponseModel<UploadedConvertrFileListResponseDataModel>
    {
        public UploadedConvertrFileListResponseModel()
        {
            Data = new UploadedConvertrFileListResponseDataModel();
        }
    }

    public class UploadedConvertrFileListResponseDataModel
    {
        public IEnumerable<UploadedConvertrFilesModel> Items { get; set; }
        public int Count { get; set; }
        public int TotalCount { get; set; }
        public bool Success { get; set; } = true;
    }
}
