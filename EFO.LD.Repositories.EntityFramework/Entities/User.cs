using EFO.LD.Core.Enums;
using EFO.LD.Repositories.EntityFramework.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Repositories.EntityFramework.Entities
{
    public class User : BaseTracked
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string MobileNumber { get; set; }
        public UserProviderTypeEnum ProviderType { get; set; }
        public string ProviderTypeName { get; set; }
        public bool IsPasswordResetRequired { get; set; }
        public bool IsActive { get; set; }
        public bool IsLocked { get; set; }
    }
}
