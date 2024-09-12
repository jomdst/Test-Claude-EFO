using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Core.Extensions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Polly;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using EFO.LD.Lambda.Base;

namespace EFO.LD.API.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddJWTAuthentication(this IServiceCollection services)
        {
            var authConfig = ConfigurationFactory.GetConfig<AuthServiceSettings>("AuthServiceSettings");
            string validIssuer = $"https://cognito-idp.{authConfig.AWSRegion}.amazonaws.com/{authConfig.UserPoolId}";

            var keys = Policy
                        .Handle<WebException>()
                        .WithRetryPolicy()
                        .InvokeResiliently<IEnumerable<SecurityKey>>(() =>
                        {
                            // get JsonWebKeySet from AWS
                            var json = new WebClient().DownloadString(validIssuer + "/.well-known/jwks.json");
                            // serialize the result
                            var keys = JsonConvert.DeserializeObject<JsonWebKeySet>(json).Keys;
                            // cast the result to be the type expected by IssuerSigningKeyResolver
                            return (IEnumerable<SecurityKey>)keys;
                        });


            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                 .AddJwtBearer(options =>
                 {
                     options.TokenValidationParameters = new TokenValidationParameters
                     {
                         IssuerSigningKeyResolver = (s, securityToken, identifier, parameters) =>
                         {
                             return keys;
                         },
                         ValidIssuer = validIssuer,
                         ValidateIssuerSigningKey = authConfig.ValidateIssuerSigningKey,
                         ValidateIssuer = authConfig.ValidateIssuer,
                         ValidateLifetime = authConfig.ValidateLifetime,
                         ValidateAudience = authConfig.ValidateAudience
                     };

                     options.Events = new JwtBearerEvents()
                     {
                         //OnTokenValidated = c =>
                         //{
                         //    try
                         //    {
                         //        var pxUserIdClaim = c.Principal.FindFirst(ClaimTypes.NameIdentifier);
                         //        if (pxUserIdClaim != null)
                         //        {
                         //            XrayUtils.AddXRayAnnotation(XrayAnnotationConstants.UserId, pxUserIdClaim.Value.ToLower());
                         //            Console.WriteLine(pxUserIdClaim.Value.ToLower());
                         //        }
                         //        var emailClaim = c.Principal.FindFirst(ClaimTypes.Email);
                         //        if (emailClaim != null)
                         //        {
                         //            XrayUtils.AddXRayAnnotation(XrayAnnotationConstants.Email, emailClaim.Value.ToLower());
                         //            Console.WriteLine(emailClaim.Value.ToLower());
                         //        }
                         //    }
                         //    catch (Exception ex)
                         //    {
                         //    }

                         //    return Task.CompletedTask;
                         //},
                         OnAuthenticationFailed = c =>
                         {
                             if (c.Exception != null)
                             {
                                 Console.WriteLine($"AuthenticationFailed: {c.Exception.Message}");
                             }

                             return Task.CompletedTask;
                         }
                     };
                 });
        }

        public class LoggingJwtSecurityTokenHandler : JwtSecurityTokenHandler
        {
            public override ClaimsPrincipal ValidateToken(string securityToken, TokenValidationParameters validationParameters, out SecurityToken validatedToken)
            {
                try
                {
                    var principal = base.ValidateToken(securityToken, validationParameters, out validatedToken);
                    return principal;
                }
                catch (Exception ex)
                {
                    //log the error
                    throw;
                }
            }
        }
    }
}
