using Amazon.Lambda.Core;
using Amazon.Lambda.SQSEvents;
using AutoMapper;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Transformation;
using EFO.LD.Core.Utils;
using EFO.LD.Gateways.Convertr;
using EFO.LD.Lambda.Base;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using EFO.LD.Repositories.EntityFramework.Repositories;
using EFO.LD.Service;
using Microsoft.Extensions.DependencyInjection;

[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace EFO.LD.Handlers.InvalidLeadReasons;

public class Function : BaseLambdaEntryPoint<IInvalidLeadReasonsHandler>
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

        services.AddSingleton<ConvertrSettings>((srv) =>
               SecretManagerHelper.GetAwsSecret<ConvertrSettings>(efoSettings.ConvertrCredentialsSecretName).GetAwaiter().GetResult()
        );

        // Handlers
        services.AddScoped<IInvalidLeadReasonsHandler, InvalidLeadReasonsHandler>();

        services.AddSingleton<ConvertrSettings>((srv) =>
               SecretManagerHelper.GetAwsSecret<ConvertrSettings>(efoSettings.ConvertrCredentialsSecretName).GetAwaiter().GetResult()
        );

        // Repositories                       
        services.AddScoped<IAdestraRepository, AdestraRepository>();

        // Services      
        services.AddScoped<ISQSPublisher, SQSPublisher>();
        services.AddScoped<IInvalidLeadsService, InvalidLeadsService>();

        //Gateways
        services.AddScoped<IConvertrGateway, ConvertrGateway>();
    }

    public void FunctionHandler(SQSEvent sqsEvent, ILambdaContext context)
    {
        Execute<Task>(handler =>
        {
            foreach (var message in sqsEvent.Records)
            {
                handler.Handle(message, context);
            }

            return Task.CompletedTask;
        });
    }
}
