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

// Assembly attribute to enable the Lambda function's JSON input to be converted into a .NET class.
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace EFO.LD.Handlers.WPSubmission
{
    public class Function : BaseLambdaEntryPoint<IWPSubmissionHandler>
    {
        protected override void RegisterServices(IServiceCollection services)
        {
            // Configuration
            services.AddSingleton<IContentHubSettings>((srv) =>
                ConfigurationFactory.GetConfig<ContentHubSettings>("ContentHubSettings")
            );

            services.AddSingleton<EfoSettings>((srv) =>
              ConfigurationFactory.GetConfig<EfoSettings>("EfoSettings")
            );

            services.AddScoped<IWPSubmissionHandler, WPSubmissionHandler>();
            services.AddScoped<IEfoService, EfoService>();
            services.AddScoped<IEfoSubmissionRepository, EfoSubmissionRepository>();
            services.AddScoped<IWordPressGateway, WordPressGateway>();
        }

        public void FunctionHandler(object evnt, ILambdaContext context)
        {
            Execute((handler) =>
            {
                handler.Handle();
            });
        }
    }
}
