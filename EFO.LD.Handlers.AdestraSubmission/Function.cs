using Amazon.Lambda.Core;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Gateways.Adestra;
using EFO.LD.Handlers.AdestraSubmission.Handlers;
using EFO.LD.Lambda.Base;
using EFO.LD.Service;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static EFO.LD.Handlers.AdestraSubmission.Handlers.AdestraSubmissionHandler;

// Assembly attribute to enable the Lambda function's JSON input to be converted into a .NET class.
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]
namespace EFO.LD.Handlers.AdestraSubmission
{
    public class Function : BaseLambdaEntryPoint<IAdestraSubmissionHandler>
    {
        protected override void RegisterServices(IServiceCollection services)
        {

            // Configuration
            var efoSettings = ConfigurationFactory.GetConfig<EfoSettings>("EfoSettings");
            services.AddSingleton<EfoSettings>(efoSettings);

            // Handlers
            services.AddScoped<IAdestraSubmissionHandler, AdestraSubmissionHandler>();

            // Services
            services.AddScoped<IAdestraService, AdestraService>();

            // Repositories


            // Gateways
            services.AddScoped<IAdestraGateway, AdestraGateway>();
        }

        public void FunctionHandler(object evnt, ILambdaContext context)
        {
            Execute<Task>(handler =>
            {
                handler.Handle((x) => this.ResetAlarm(x));

                return Task.CompletedTask;
            });
        }
    }
}
