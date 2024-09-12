using EFO.LD.Core.Enums;
using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class LoggedOnUserModel
    {
        public long Id { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }
        public bool IsLocked { get; set; }
        public bool IsPasswordResetRequired { get; set; }
        public UserProviderTypeEnum ProviderType { get; set; }
        public string ProviderTypeName { get; set; }
        public string DXClaims { get; set; }
        public IEnumerable<GroupModel> Groups { get; set; }
        public IEnumerable<OrganizationModel> Organizations { get; set; }
        public DateTime CreatedOn { get; set; }
        public long CreatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
        public long UpdatedBy { get; set; }
    }

}
