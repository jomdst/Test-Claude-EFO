using DSG.Analaytics.Gateways.WordPress;
using EFO.LD.Core.Constants;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Lambda.Base;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Handlers.WPSubmission.Handlers
{

    public interface IWPSubmissionHandler : IHandler
    {
        void Handle();
    }

    public class WPSubmissionHandler : IWPSubmissionHandler
    {
        EfoSettings _efoSettings;

        private readonly IEfoService _efoService;
        private readonly IWordPressGateway _wordPressGateway;

        public WPSubmissionHandler(
            EfoSettings efoSettings,
            IEfoService efoService,
            IWordPressGateway wordPressGateway
            ) 
        {
            _efoSettings = efoSettings;
            _efoService = efoService;
            _wordPressGateway = wordPressGateway;
        }

        public void Handle() 
        {
            try
            {
                var submissionTime = DateTime.Now;

                var timeInSeconds = 2592000; // 1 Hour

                Console.WriteLine($"Check if theres a Submission Entry: {submissionTime}");

                var entries = _efoService.GetEntries(timeInSeconds, null);

                if(entries != null)
                {
                    var campaignId = entries.FirstOrDefault().Path;

                    var result = this.EntriesParseData(entries);

                    var campaignEntry = _efoService.GetEntries(timeInSeconds, null);
                }
                else
                {
                    Console.WriteLine($"No Submission entry for this time: {submissionTime}");
                }

            }
            catch (Exception error)
            {
                MetricUtils.RecordCounter(MetricConstants.UNHANDLED_ERROR);
                throw;
            }
        }

        private Dictionary<string, string> EntriesParseData(JToken token)
        {
            var response = new Dictionary<string, string>();

            var values = token.FirstOrDefault();

            foreach (var innerValues in values)
            {
                var fieldValues = innerValues.ToArray();

                foreach (var field in fieldValues)
                {
                    foreach (var item in ((JObject)field))
                    {
                        response.Add(item.Key.ToString(), item.Value.ToString());
                    }
                }
            }

            return response;
        }
    }
}
