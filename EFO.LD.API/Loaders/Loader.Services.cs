using Amazon.Extensions.CognitoAuthentication;
using DSG.Analaytics.Gateways.WordPress;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Settings;
using EFO.LD.Gateways.Contact;
using EFO.LD.Gateways.Convertr;
using EFO.LD.Lambda.Base;
using EFO.LD.Repositories.DynamoDB;
using EFO.LD.Repositories.S3;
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

            services.AddSingleton<AuthServiceSettings>((srv) =>
                ConfigurationFactory.GetConfig<AuthServiceSettings>("EventBridgeSettings")
            );

            services.AddSingleton<IEventBridgeSettings>((srv) =>
                ConfigurationFactory.GetConfig<EventBridgeSettings>("EventBridgeSettings")
            );

            services.AddSingleton<ContactSettings>((srv) =>
              ConfigurationFactory.GetConfig<ContactSettings>("ContactSettings")
            );

            services.AddSingleton<IConvertrSettings>((srv) =>
              ConfigurationFactory.GetConfig<ConvertrSettings>("ConvertrSettings")
            );

            services.AddSingleton<EfoSettings>((srv) =>
              ConfigurationFactory.GetConfig<EfoSettings>("EfoSettings")
            );

            services.AddSingleton<IS3Settings>((srv) =>
               ConfigurationFactory.GetConfig<S3Settings>("S3Settings")
            );

            // Services
            services.AddScoped<IContactService, ContactService>();
            services.AddScoped<IEfoService, EfoService>();
            services.AddScoped<ISQSPublisher, SQSPublisher>();
            services.AddScoped<ILeadFile, LeadFileService>();


            // Repositories
            services.AddScoped<IEfoSubmissionRepository, EfoSubmissionRepository>();
            services.AddScoped<IFileRepository, S3Repository>();

            // Gateways
            services.AddScoped<IContactGateway, ContactGateway>();
            services.AddScoped<IConvertrGateway, ConvertrGateway>();
            services.AddScoped<IWordPressGateway, WordPressGateway>();

            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
        }
    }
}
