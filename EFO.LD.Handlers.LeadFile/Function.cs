using Amazon.Lambda.Core;
using Amazon.Lambda.SQSEvents;
using AutoMapper;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Transformation;
using EFO.LD.Core.Utils;
using EFO.LD.Lambda.Base;
using EFO.LD.Service;
using Microsoft.Extensions.DependencyInjection;

// Assembly attribute to enable the Lambda function's JSON input to be converted into a .NET class.
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace EFO.LD.Handlers.LeadFile
{
    public class Function : BaseLambdaEntryPoint<ILeadFileHandler>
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

            //services.AddSingleton<ContactSettings>((srv) =>
            //    Core.Utils.SecretManagerHelper.GetAwsSecret<ContactSettings>(efoSettings.ContactCredentialsSecretName).GetAwaiter().GetResult()
            //);

            //services.AddSingleton<ConvertrSettings>((srv) =>
            //    Core.Utils.SecretManagerHelper.GetAwsSecret<ConvertrSettings>(efoSettings.ConvertrCredentialsSecretName).GetAwaiter().GetResult()            
            //);

            // Handlers
            services.AddScoped<ILeadFileHandler,LeadFileHandler>();

            // Services
            //services.AddScoped<LeadFileService, EfoService>();

            // Repositories
            //services.AddScoped<IEfoSubmissionRepository, EfoSubmissionRepository>();

          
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
