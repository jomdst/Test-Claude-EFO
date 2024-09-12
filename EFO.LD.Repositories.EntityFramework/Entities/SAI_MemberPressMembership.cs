using EFO.LD.Repositories.EntityFramework.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Entities
{
    public class SAI_MemberPressMembership : BaseTracked
    {
        public long MembershipId { get; set; }
        public string MembershipTitle { get; set; }
        public string MembershipStatus { get; set; }
        public bool? IsFreeTrial { get; set; }
        public bool? IsBulkUpload { get; set; }
    }
}
