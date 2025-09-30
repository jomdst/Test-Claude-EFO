using DSG.Analaytics.Gateways.WordPress;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Gateways.Adestra;
using EFO.LD.Gateways.Contact;
using EFO.LD.Gateways.ContentHub;
using EFO.LD.Gateways.Convertr;
using EFO.LD.Repositories.DynamoDB;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using EFO.LD.Repositories.EntityFramework.Repositories;
using EFO.LD.Repositories.S3;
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
                ConfigurationFactory.GetConfig<AuthServiceSettings>("AuthServiceSettings")
            );

            services.AddSingleton<IEventBridgeSettings>((srv) =>
                ConfigurationFactory.GetConfig<EventBridgeSettings>("EventBridgeSettings")
            );

            services.AddSingleton<ConvertrSettings>((srv) =>
              ConfigurationFactory.GetConfig<ConvertrSettings>("ConvertrSettings")
            );

            services.AddSingleton<IS3Settings>((srv) =>
               ConfigurationFactory.GetConfig<S3Settings>("S3Settings")
            );

            var efoSettings = ConfigurationFactory.GetConfig<EfoSettings>("EfoSettings");
            services.AddSingleton<EfoSettings>(efoSettings);

            services.AddSingleton<ICmsSiteListSettings>((srv) =>
               ConfigurationFactory.GetConfig<CmsSiteListSettings>("CmsSiteListSettings")
            );

            services.AddSingleton<ContactSettings>((srv) =>
                SecretManagerHelper.GetAwsSecret<ContactSettings>(efoSettings.ContactCredentialsSecretName, efoSettings).GetAwaiter().GetResult()
            );

            services.AddSingleton<ConvertrSettings>((srv) =>
                SecretManagerHelper.GetAwsSecret<ConvertrSettings>(efoSettings.ConvertrCredentialsSecretName, efoSettings).GetAwaiter().GetResult()
            );

            services.AddSingleton<ICmsSiteListSettings>((srv) =>
                SecretManagerHelper.GetAwsSecret<CmsSiteListSettings>(efoSettings.SiteSettingsSecretName, efoSettings).GetAwaiter().GetResult()
            );

            services.AddSingleton<LeadFileSettings>((srv) =>
              ConfigurationFactory.GetConfig<LeadFileSettings>("LeadFileSettings")
            );

            // Services
            services.AddScoped<IEfoService, EfoService>();
            services.AddScoped<ISQSPublisher, SQSPublisher>();
            services.AddScoped<ILeadFile, LeadFileService>();
            services.AddScoped<ICampaignService, CampaignService>();
            services.AddScoped<IAdestraService, AdestraService>();
            services.AddScoped<ILeadReprocessingService, LeadReprocessingService>();
            services.AddScoped<IReprocessLeadsService, ReprocessLeadsService>();
            services.AddScoped<IConvertrService, ConvertrService>();
            services.AddScoped<ILeadAutoUploadService, LeadAutoUploadService>();
            services.AddScoped<IInvalidLeadsService, InvalidLeadsService>();

            // Repositories
            services.AddScoped<IEfoSubmissionRepository, EfoSubmissionRepository>();
            services.AddScoped<IFileRepository, S3Repository>();
            services.AddScoped<ILeadFileDownloadRepository, LeadFileDownloadRepository>();
            services.AddScoped<ICampaignRepository, CampaignRepository>();
            services.AddScoped<IAdestraRepository, AdestraRepository>();
            services.AddScoped<ILeadReprocessingRepository, LeadReprocessingRepository>();
            services.AddScoped<IReprocessLeadsRepository, ReprocessLeadsRepository>();
            services.AddScoped<IConvertrRepository, ConvertrRepository>();
            services.AddScoped<ILeadDownloadedDetailRepository, LeadDownloadedDetailRepository>();
            services.AddScoped<ILeadAutoUploadRepository, LeadAutoUploadRepository>();
            services.AddScoped<IInvalidLeadsRepository, InvalidLeadsRepository>();

            // Gateways
            services.AddScoped<IContactGateway, ContactGateway>();
            services.AddScoped<IConvertrGateway, ConvertrGateway>();
            services.AddScoped<IWordPressGateway, WordPressGateway>();
            services.AddScoped<IAdestraGateway, AdestraGateway>();
            services.AddScoped<IContentHubGateway, ContentHubGateway>();

            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
        }
    }
}
