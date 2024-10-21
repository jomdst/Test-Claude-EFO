using DSG.Analaytics.Gateways.WordPress;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Gateways.Contact;
using EFO.LD.Gateways.Convertr;
using EFO.LD.Repositories.DynamoDB;
using EFO.LD.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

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

            // Configuration
            var efoSettings = ConfigurationFactory.GetConfig<EfoSettings>("EfoSettings");
            services.AddSingleton<EfoSettings>(efoSettings);

            services.AddSingleton<ContactSettings>((srv) =>
                SecretManagerHelper.GetAwsSecret<ContactSettings>(efoSettings.ContactCredentialsSecretName).GetAwaiter().GetResult()
            );

            services.AddSingleton<ConvertrSettings>((srv) =>
                SecretManagerHelper.GetAwsSecret<ConvertrSettings>(efoSettings.ConvertrCredentialsSecretName).GetAwaiter().GetResult()
            );

            // Services
            services.AddScoped<IContactService, ContactService>();
            services.AddScoped<IEfoService, EfoService>();
            services.AddScoped<ISQSPublisher, SQSPublisher>();
            services.AddScoped<ILeadFile, LeadFileService>();

            // Repositories
            services.AddScoped<IEfoSubmissionRepository, EfoSubmissionRepository>();

            // Gateways
            services.AddScoped<IContactGateway, ContactGateway>();
            services.AddScoped<IConvertrGateway, ConvertrGateway>();
            services.AddScoped<IWordPressGateway, WordPressGateway>();            

            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
        }
    }
}
