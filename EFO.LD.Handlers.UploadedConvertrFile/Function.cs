using Amazon.Lambda.Core;
using Amazon.Lambda.SQSEvents;
using AutoMapper;
using DSG.Analaytics.Gateways.WordPress;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Transformation;
using EFO.LD.Core.Utils;
using EFO.LD.Gateways.Contact;
using EFO.LD.Gateways.ContentHub;
using EFO.LD.Gateways.Convertr;
using EFO.LD.Lambda.Base;
using EFO.LD.Repositories.DynamoDB;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using EFO.LD.Repositories.EntityFramework.Repositories;
using EFO.LD.Repositories.S3;
using EFO.LD.Service;
using Microsoft.Extensions.DependencyInjection;

// Assembly attribute to enable the Lambda function's JSON input to be converted into a .NET class.
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace EFO.LD.Handlers.UploadedConvertrFile
{
    public class Function : BaseLambdaEntryPoint<IUploadedConvertrFileHandler>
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
            services.AddSingleton<LeadFileSettings>((srv) =>
                 ConfigurationFactory.GetConfig<LeadFileSettings>("LeadFileSettings")
            );

            services.AddSingleton<IS3Settings>((srv) =>
                ConfigurationFactory.GetConfig<S3Settings>("S3Settings")
            );

            var efoSettings = ConfigurationFactory.GetConfig<EfoSettings>("EfoSettings");
            services.AddSingleton<EfoSettings>(efoSettings);

            services.AddSingleton<ICmsSiteListSettings>((srv) =>
               ConfigurationFactory.GetConfig<CmsSiteListSettings>("CmsSiteListSettings")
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
            services.AddScoped<IUploadedConvertrFileHandler, UploadedConvertrFileHandler>();

            // Services
            services.AddScoped<ILeadFile, LeadFileService>();
            services.AddScoped<IEfoService, EfoService>();
            services.AddScoped<ISQSPublisher, SQSPublisher>();
            services.AddScoped<IConvertrService, ConvertrService>();

            // Repositories
            services.AddScoped<IEfoSubmissionRepository, EfoSubmissionRepository>();
            services.AddScoped<IFileRepository, S3Repository>();
            services.AddScoped<ILeadFileDownloadRepository, LeadFileDownloadRepository>();
            services.AddScoped<IAdestraRepository, AdestraRepository>();
            services.AddScoped<IConvertrRepository, ConvertrRepository>();
            services.AddScoped<ILeadDownloadedDetailRepository, LeadDownloadedDetailRepository>();

            // Gateways
            services.AddScoped<IConvertrGateway, ConvertrGateway>();
            services.AddScoped<IWordPressGateway, WordPressGateway>();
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
