using Amazon.Lambda.Core;
using Amazon.SQS.Model;
using EFO.LD.Core.Settings;
using EFO.LD.Gateways.Adestra;
using EFO.LD.Lambda.Base;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Amazon.Lambda.SQSEvents.SQSEvent;
using static EFO.LD.Handlers.AdestraSubmission.Handlers.AdestraSubmissionHandler;

namespace EFO.LD.Handlers.AdestraSubmission.Handlers
{
    public interface IAdestraSubmissionHandler : IHandler
    {
        Task Handle(Func<string, string> resetAlarm);
    }

    public class AdestraSubmissionHandler : IAdestraSubmissionHandler
    {
        EfoSettings _efoSettings;
        IAdestraGateway _adestraGateway;

        public AdestraSubmissionHandler(
            EfoSettings efoSettings,
            IAdestraGateway adestraGateway) 
        {
            _efoSettings = efoSettings;
            _adestraGateway = adestraGateway;
        }

        public Task Handle(Func<string, string> resetAlarm)
        {
           
            

            return Task.CompletedTask;
        }
    }
}
