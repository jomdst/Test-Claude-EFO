using EFO.LD.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class CreateUserRequestModel
    {
        public IEnumerable<CreatedUserModel> Users { get; set; }
        public IEnumerable<GroupAddedRoleRequestModel> GroupRoles { get; set; }
        public IEnumerable<long> OrganizationIds { get; set; }
    }

    public class CreatedUserModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string MobileNumber { get; set; }
        public UserProviderTypeEnum ProviderType { get; set; }
        public string Password { get; set; }
    }



    public class CreateIntegratedUserRequestModel
    {
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public UserProviderTypeEnum ProviderType { get; set; }
        public IEnumerable<GroupAddedRoleRequestModel> GroupRoles { get; set; }
        public IEnumerable<long> OrganizationIds { get; set; }
    }

    public class GroupAddedRoleRequestModel
    {
        public long GroupId { get; set; }
        public long? OrgId { get; set; }
        public IEnumerable<long> RoleIds { get; set; }
    }
}
