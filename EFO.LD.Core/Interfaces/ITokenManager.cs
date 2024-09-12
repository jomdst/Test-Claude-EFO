using Amazon.Lambda.APIGatewayEvents;
using EFO.LD.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface ITokenManager
    {
        ClaimsPrincipal ValidateToken(IDictionary<string, string> headers);
        ClaimsPrincipal ValidateToken(APIGatewayProxyRequest request);
        ClaimsPrincipal ValidateToken(AuthorizationRequestModel request);
        bool Authorize(APIGatewayProxyRequest request);
        ClaimsPrincipal ValidateToken(string userToken);
        ClaimsPrincipal ValidateTokenJumpcloud(string userToken);
    }
}
