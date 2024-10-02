using Amazon.Extensions.CognitoAuthentication;
using DSG.Analaytics.Gateways.WordPress;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Settings;
using EFO.LD.Gateways.Contact;
using EFO.LD.Lambda.Base;
using EFO.LD.Repositories.DynamoDB;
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

            services.AddSingleton<ContactSettings>((srv) =>
              ConfigurationFactory.GetConfig<ContactSettings>("ContactSettings")
            );

            services.AddSingleton<EfoSettings>((srv) =>
              ConfigurationFactory.GetConfig<EfoSettings>("EfoSettings")
            );

            // Services
            services.AddScoped<IContactService, ContactService>();
            services.AddScoped<IEfoService, EfoService>();

            // Repositories
            services.AddScoped<IEfoSubmissionRepository, EfoSubmissionRepository>();

            // Gateways
            services.AddScoped<IContactGateway, ContactGateway>();
            services.AddScoped<IWordPressGateway, WordPressGateway>();

            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
        }
    }
}
