using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class LoggedOnUserRequestModel
    {
        public string UserToken { get; set; }
    }

    public class JumpcloudLoggedInToken
    {
        public string AuthorizationCode {  get; set; }
        public string Token { get; set; }
        public string Email { get; set; }
        public long? OrgId { get; set; }
    }
}
