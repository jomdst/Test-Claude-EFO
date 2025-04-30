using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EFO.LD.Core.Models.LeadProcessing
{
    public class LeadProcessingResponseListModel : BaseResponseModel<LeadProcessingResponseListDataModel>
    {
        public LeadProcessingResponseListModel()
        {
            Data = new LeadProcessingResponseListDataModel();
        }
    }
    public class LeadProcessingResponseListDataModel
    {
        public IEnumerable<LeadProcessingModel> Items { get; set; }
        public int Count { get; set; }
        public int TotalCount { get; set; }
        public bool Success { get; set; } = true;
    }
}
