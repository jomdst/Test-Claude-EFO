using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace EFO.LD.Core.Interfaces
{
    public interface ITokenAuthorizer
    {
        string ExtractUsernameFromToken(HttpRequest request);
        string ExtractUsernameFromToken(IDictionary<string, StringValues> headers);
    }
}
