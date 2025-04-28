using EFO.LD.Handlers.WPSubmission.Handlers;
using EFO.LD.Lambda.Base;
using Amazon.Lambda.Core;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFO.LD.Core.Interfaces;
using EFO.LD.Repositories.DynamoDB;
using EFO.LD.Core.Settings;
using DSG.Analaytics.Gateways.WordPress;
using EFO.LD.Service;
using EFO.LD.Gateways.Contact;
using AutoMapper;
using EFO.LD.Core.Transformation;
using EFO.LD.Gateways.Convertr;
using EFO.LD.Core.Utils;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using EFO.LD.Repositories.EntityFramework.Repositories;
using Amazon.Lambda.SQSEvents;

// Assembly attribute to enable the Lambda function's JSON input to be converted into a .NET class.
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace EFO.LD.Handlers.WPSubmission
{
    public class Function : BaseLambdaEntryPoint<IWPSubmissionHandler>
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

            services.AddSingleton<ContactSettings>((srv) =>
                Core.Utils.SecretManagerHelper.GetAwsSecret<ContactSettings>(efoSettings.ContactCredentialsSecretName).GetAwaiter().GetResult()
            );

            services.AddSingleton<ConvertrSettings>((srv) =>
                Core.Utils.SecretManagerHelper.GetAwsSecret<ConvertrSettings>(efoSettings.ConvertrCredentialsSecretName).GetAwaiter().GetResult()
            );

            // Handlers
            services.AddScoped<IWPSubmissionHandler, WPSubmissionHandler>();

            // Services
            services.AddScoped<IEfoService, EfoService>();
            services.AddScoped<IContactService, ContactService>();
            services.AddScoped<ISQSPublisher, SQSPublisher>();
            services.AddScoped<ICampaignService, CampaignService>();

            // Repositories
            services.AddScoped<IEfoSubmissionRepository, EfoSubmissionRepository>();
            services.AddScoped<ICampaignRepository, CampaignRepository>();
            services.AddScoped<IAdestraRepository, AdestraRepository>();

            // Gateways
            services.AddScoped<IContactGateway, ContactGateway>();
            services.AddScoped<IWordPressGateway, WordPressGateway>();
            services.AddScoped<IConvertrGateway, ConvertrGateway>();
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
