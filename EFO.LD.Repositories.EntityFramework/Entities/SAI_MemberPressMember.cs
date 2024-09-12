using EFO.LD.Repositories.EntityFramework.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Entities
{
    public class SAI_MemberPressMember : BaseTracked
    {
        public long MemberId { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public long MembershipId { get; set; }
        public string MembershipTitle { get; set; }
        public long? MemberSubscriptionId { get; set; }
        public string SubscriptionKey { get; set; }
        public string EventType { get; set; }
        public long? HivebriteUserId { get; set; }
        public long? HivebriteRoleId { get; set; }
        public long? HivebriteGroupId { get; set; }

    }
}
