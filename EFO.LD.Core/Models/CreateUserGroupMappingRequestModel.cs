using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class CreateUserGroupMappingRequestModel
    {
        public long GroupId { get; set; }
        public long? OrgId { get; set; }
        public IEnumerable<long> UserIds { get; set; }
    }

    public class ChangePasswordRequestModel
    {
        public long UserId { get; set; }
        public string Email { get; set; }
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }
    }

    public class GetUserListRequestModel : BaseListRequestModel
    {
    }

    public class SetPasswordRequestModel
    {
        public string Email { get; set; }
        public string NewPassword { get; set; }
    }
}
