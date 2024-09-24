using EFO.LD.Core.Dto.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Dto
{
    public class SAI_MemberPressMembershipDto : BaseTrackedDto
    {
        public long MembershipId { get; set; }
        public string MembershipTitle { get; set; }
        public string MembershipStatus { get; set; }
        public bool? IsFreeTrial { get; set; }
        public bool? IsBulkUpload { get; set; }
    }
}
