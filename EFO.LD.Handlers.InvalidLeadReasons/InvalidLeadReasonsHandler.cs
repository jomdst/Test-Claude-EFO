using Amazon.Lambda.Core;
using EFO.LD.Core.Constants;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Utils;
using EFO.LD.Lambda.Base;
using System.Diagnostics;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Handlers.InvalidLeadReasons
{
    public interface IInvalidLeadReasonsHandler : IHandler
    {
        Task Handle(SQSMessage message, ILambdaContext context);
    }

    public class InvalidLeadReasonsHandler : IInvalidLeadReasonsHandler
    {
        private readonly IInvalidLeadsService _invalidLeadsService;

        public InvalidLeadReasonsHandler(IInvalidLeadsService invalidLeadsService)
        {
            _invalidLeadsService = invalidLeadsService;
        }

        public Task Handle(SQSMessage message, ILambdaContext context)
        {
            Stopwatch stopWatch = new Stopwatch();
            stopWatch.Start();

            Console.WriteLine($"Initializing invalid leads batch job");

            MetricUtils.RecordCounter(MetricConstants.InvalidLeads.INVALID_LEADS_TRIGGERED);

            try
            {
                MetricUtils.TrackDuration(
                MetricConstants.InvalidLeads.INVALID_LEADS_DURATION,
                () =>
                {
                    _invalidLeadsService.SaveProcessorJobLeads();
                });
            }
            catch (Exception ex)
            {
                MetricUtils.RecordCounter(MetricConstants.InvalidLeads.INVALID_LEADS_ERROR_COUNT);
                Console.WriteLine($"Leads list crawler - Error: {ex.Message} StackTrace: {ex.StackTrace} Source: {ex.Source}");
            }

            stopWatch.Stop();

            TimeSpan ts = stopWatch.Elapsed;

            // Format and display the TimeSpan value
            string elapsedTime = string.Format("{0:00}:{1:00}:{2:00}.{3:00}", ts.Hours, ts.Minutes, ts.Seconds, ts.Milliseconds / 10);

            Console.WriteLine($"Done processing invalid leads batch job - {elapsedTime}");

            return Task.CompletedTask;
        }
    }
}
