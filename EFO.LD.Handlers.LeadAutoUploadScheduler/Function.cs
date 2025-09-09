using Amazon.Lambda.Core;
using Amazon.Lambda.SQSEvents;
using AutoMapper;
using DSG.Analaytics.Gateways.WordPress;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Transformation;
using EFO.LD.Core.Utils;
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

namespace EFO.LD.Handlers.LeadAutoUploadScheduler;

public class Function : BaseLambdaEntryPoint<ILeadAutoUploadSchedulerHandler>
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

      
        // Handlers
        services.AddScoped<ILeadAutoUploadSchedulerHandler, LeadAutoUploadSchedulerHandler>();

        // Configuration
        var efoSettings = ConfigurationFactory.GetConfig<EfoSettings>("EfoSettings");
        services.AddSingleton<EfoSettings>(efoSettings);
        
        services.AddSingleton<LeadFileSettings>((srv) =>
               ConfigurationFactory.GetConfig<LeadFileSettings>("LeadFileSettings")
        );

        services.AddSingleton<ICmsSiteListSettings>((srv) =>
            SecretManagerHelper.GetAwsSecret<CmsSiteListSettings>(efoSettings.SiteSettingsSecretName).GetAwaiter().GetResult()
        );

        services.AddSingleton<ConvertrSettings>((srv) =>
               SecretManagerHelper.GetAwsSecret<ConvertrSettings>(efoSettings.ConvertrCredentialsSecretName).GetAwaiter().GetResult()
        );

        // Repositories       
        services.AddScoped<IEfoSubmissionRepository, EfoSubmissionRepository>();
        services.AddScoped<ILeadAutoUploadRepository, LeadAutoUploadRepository>();
        services.AddScoped<IAdestraRepository, AdestraRepository>();
        services.AddScoped<ILeadDownloadedDetailRepository, LeadDownloadedDetailRepository>();

        // Services      
        services.AddScoped<ISQSPublisher, SQSPublisher>();
        services.AddScoped<ILeadAutoUploadService, LeadAutoUploadService>();


        //Geteways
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
                handler.Handle(message, context);
            }

            return Task.CompletedTask;
        });
    }
}
