using Amazon.Lambda.Core;
using EFO.LD.Lambda.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Handlers.LeadFile
{
    public interface ILeadFileHandler : IHandler
    {
        Task Handle(SQSMessage record, ILambdaContext context, Func<string, string> resetAlarm);
    }
    public class LeadFileHandler : ILeadFileHandler
    {
        public Task Handle(SQSMessage record, ILambdaContext context, Func<string, string> resetAlarm)
        {
            throw new NotImplementedException();
        }
    }
}
