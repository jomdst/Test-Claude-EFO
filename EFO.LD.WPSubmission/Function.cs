using EFO.LD.Handlers.WPSubmission.Handlers;
using EFO.LD.Lambda.Base;
using Amazon.Lambda.Core;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Assembly attribute to enable the Lambda function's JSON input to be converted into a .NET class.
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace EFO.LD.Handlers.WPSubmission
{
    public class Function : BaseLambdaEntryPoint<IWPSubmissionHandler>
    {
        protected override void RegisterServices(IServiceCollection services)
        {
            services.AddScoped<IWPSubmissionHandler, WPSubmissionHandler>();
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
