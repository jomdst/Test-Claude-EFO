using Amazon.Extensions.CognitoAuthentication;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Settings;
using EFO.LD.Lambda.Base;
using EFO.LD.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.API.Loaders
{
    public partial class Loader
    {
        private static void LoadServices(IServiceCollection services)
        {
            // Configuration
            services.AddSingleton<IContentHubSettings>((srv) =>
                ConfigurationFactory.GetConfig<ContentHubSettings>("ContentHubSettings")
            );

            services.AddSingleton<IEventBridgeSettings>((srv) =>
                ConfigurationFactory.GetConfig<EventBridgeSettings>("EventBridgeSettings")
            );

            services.AddSingleton<AuthServiceSettings>((srv) =>
              ConfigurationFactory.GetConfig<AuthServiceSettings>("AuthServiceSettings")
            );

            // Services

            //services.AddScoped<IEmailManager, EmailManager>();
            //services.AddScoped<IEventBridgePublisher, EventBridgePublisher>();

            // Repositories
            //services.AddScoped<IUserRepository, UserRepository>();
            
            //services.AddScoped<IJumpcloudGateway, JumpcloudGateway>();

            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
        }
    }
}
