using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Service
{
    public class ContentHubControllerBase : ControllerBase
    {
        private readonly IHttpContextAccessor httpContextAccessor;

        /// <summary>
        /// Initializes a new instance of <see cref="RequestBase"/> class
        /// </summary>
        /// <param name="httpContextAccessor"></param>
        public ContentHubControllerBase(IHttpContextAccessor httpContextAccessor)
        {
            this.httpContextAccessor = httpContextAccessor;
        }

        private string GetClaimValue(string key)
        {
            var claim = httpContextAccessor.HttpContext.User.FindFirst(key);
             return claim?.Value;
        }

        /// <summary>
        /// The current cognito user id from the given token
        /// </summary>
        public string SystemUserId
        {
            get
            {
                return GetClaimValue("cognito:username");
            }
        }

        /// <summary>
        /// The current email address from the given token
        /// </summary>
        public string Email
        {
            get
            {
               return GetClaimValue("username") == null ? GetClaimValue(ClaimTypes.Email) : GetClaimValue("username");
            }
        }
    }
}
