using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Amazon.Lambda.Core;
using Amazon.Lambda.SQSEvents;
using AutoMapper;
using DSG.Analaytics.Gateways.WordPress;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Transformation;
using EFO.LD.Core.Utils;
using EFO.LD.Gateways.Adestra;
using EFO.LD.Gateways.ContentHub;
using EFO.LD.Gateways.Convertr;
using EFO.LD.Lambda.Base;
using EFO.LD.Repositories.DynamoDB;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using EFO.LD.Repositories.EntityFramework.Repositories;
using EFO.LD.Service;
using Microsoft.Extensions.DependencyInjection;

// Assembly attribute to enable the Lambda function's JSON input to be converted into a .NET class.
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace EFO.LD.Handlers.SaveLead
{
    public class Function : BaseLambdaEntryPoint<ISaveLeadHandler>
    {
        protected override void RegisterServices(IServiceCollection services)
        {
            // AutoMapper Provider
            Func<IServiceProvider, IMapper> autoMapperProviderFactory =
                serviceFactory =>
                {
                    using (serviceFactory.CreateScope())
                    {
                        var config = new MapperConfigurationExpression();

                        config.AddProfile<MappingProfiles>();

                        var mapperConfig = new MapperConfiguration(config);
                        mapperConfig.AssertConfigurationIsValid();

                        return new Mapper(mapperConfig);
                    }
                };

            services.AddSingleton(autoMapperProviderFactory);

            // Configuration
            var efoSettings = ConfigurationFactory.GetConfig<EfoSettings>("EfoSettings");
            services.AddSingleton<EfoSettings>(efoSettings);

            services.AddSingleton<ICmsSiteListSettings>((srv) =>
               ConfigurationFactory.GetConfig<CmsSiteListSettings>("CmsSiteListSettings")
            );

            services.AddSingleton<LeadFileSettings>((srv) =>
              ConfigurationFactory.GetConfig<LeadFileSettings>("LeadFileSettings")
            );

            services.AddSingleton<ICmsSiteListSettings>((srv) =>
                SecretManagerHelper.GetAwsSecret<CmsSiteListSettings>(efoSettings.SiteSettingsSecretName).GetAwaiter().GetResult()
            );

            services.AddSingleton<ContactSettings>((srv) =>
                SecretManagerHelper.GetAwsSecret<ContactSettings>(efoSettings.ContactCredentialsSecretName).GetAwaiter().GetResult()
            );

            services.AddSingleton<ConvertrSettings>((srv) =>
                SecretManagerHelper.GetAwsSecret<ConvertrSettings>(efoSettings.ConvertrCredentialsSecretName).GetAwaiter().GetResult()
            );

            // Handlers
            services.AddScoped<ISaveLeadHandler, SaveLeadHandler>();

            // Services
            services.AddScoped<IEfoService, EfoService>();
            services.AddScoped<ISQSPublisher, SQSPublisher>();
            services.AddScoped<ICampaignService, CampaignService>();
            services.AddScoped<IAdestraService, AdestraService>();

            // Repositories
            services.AddScoped<IAdestraRepository, AdestraRepository>();
            services.AddScoped<IEfoSubmissionRepository, EfoSubmissionRepository>();
            services.AddScoped<ICampaignRepository, CampaignRepository>();
            services.AddScoped<ILeadDownloadedDetailRepository, LeadDownloadedDetailRepository>();

            // Gateways
            services.AddScoped<IAdestraGateway, AdestraGateway>();
            services.AddScoped<IWordPressGateway, WordPressGateway>();
            services.AddScoped<IConvertrGateway, ConvertrGateway>();
            services.AddScoped<IContentHubGateway, ContentHubGateway>();
        }

        public void FunctionHandler(SQSEvent evnt, ILambdaContext context)
        {
            Execute<Task>(handler =>
            {
                foreach (var message in evnt.Records)
                {
                    handler.Handle(message, context, (x) => this.ResetAlarm(x));
                }

                return Task.CompletedTask;
            });
        }
    }
}
