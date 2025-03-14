using Amazon.Lambda.Core;
using Amazon.Lambda.SQSEvents;
using AutoMapper;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Transformation;
using EFO.LD.Core.Utils;
using EFO.LD.Handlers.ProcessTALSuppression.Handlers;
using EFO.LD.Lambda.Base;
using EFO.LD.Repositories.DynamoDB;
using EFO.LD.Repositories.S3;
using EFO.LD.Service;
using Microsoft.Extensions.DependencyInjection;

// Assembly attribute to enable the Lambda function's JSON input to be converted into a .NET class.
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace EFO.LD.Handlers.ProcessTALSuppression
{
    public class Function : BaseLambdaEntryPoint<ITALSuppressionHandler>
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

            // Handlers
            services.AddScoped<ITALSuppressionHandler, TALSuppressionHandler>();

            // Services
            services.AddScoped<ITALSuppressionService, TALSuppressionService>();
            services.AddScoped<ISQSPublisher, SQSPublisher>();

            // Repositories
            services.AddScoped<ITALSuppressionRepository, TALSuppressionRepository>();
            services.AddScoped<IFileRepository, S3Repository>();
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
