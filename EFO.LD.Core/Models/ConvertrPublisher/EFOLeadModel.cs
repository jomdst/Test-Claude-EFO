using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.ConvertrPublisher
{
    public class EFOGenericResult<T>
    {
        public List<T> Items { get; set; } = new List<T>();
        public int Skip { get; set; }
        public int Take { get; set; }
        public int TotalCount { get; set; }
    }

    public class EFOLeadModel
    {
        public string Pk { get; set; } = string.Empty;
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int FormId { get; set; }
        public int CampaignId { get; set; }
        public string MergedDetailsJson { get; set; } = string.Empty;
    }

    public class PublisherFieldsModel
    {
        public string FormName { get; set; } = string.Empty;
        public int FormId { get; set; }
        public List<string> Fields { get; set; } = new List<string>();
    }
}
