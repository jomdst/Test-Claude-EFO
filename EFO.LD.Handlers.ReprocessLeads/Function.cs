using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using Amazon.Lambda.SQSEvents;
using AutoMapper;
using DSG.Analaytics.Gateways.WordPress;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Transformation;
using EFO.LD.Core.Utils;
using EFO.LD.Gateways.Adestra;
using EFO.LD.Lambda.Base;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using EFO.LD.Repositories.EntityFramework.Repositories;
using EFO.LD.Service;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Assembly attribute to enable the Lambda function's JSON input to be converted into a .NET class.
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]
namespace EFO.LD.Handlers.ReprocessLeads
{
    public class Function : BaseLambdaEntryPoint<ILeadsListItemsHandler>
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

            services.AddSingleton<ICmsSiteListSettings>((srv) =>
                Core.Utils.SecretManagerHelper.GetAwsSecret<CmsSiteListSettings>(efoSettings.SiteSettingsSecretName).GetAwaiter().GetResult()
            );

            // Handlers
            services.AddScoped<ILeadsListItemsHandler, ReprocessLeadsHandler>();

            // Services
            services.AddScoped<IAdestraService, AdestraService>();
            services.AddScoped<ISQSPublisher, SQSPublisher>();
            services.AddScoped<IReprocessLeadsService, ReprocessLeadsService>();

            // Repositories
            services.AddScoped<IAdestraRepository, AdestraRepository>();
            services.AddScoped<IReprocessLeadsRepository, ReprocessLeadsRepository>();

            // Gateways
            services.AddScoped<IAdestraGateway, AdestraGateway>();
            services.AddScoped<IWordPressGateway, WordPressGateway>();
        }

        public APIGatewayProxyResponse FunctionHandler(APIGatewayProxyRequest request, ILambdaContext context)
        {
            return Execute<APIGatewayProxyResponse>((handler) =>
            {
                return handler.Handle(request, context);
            });
        }
    }
}
