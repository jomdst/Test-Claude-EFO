

using EFO.LD.Core.Settings;
using Newtonsoft.Json;

namespace EFO.LD.Handlers.WPDistributor
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "DEVELOP");
                Environment.SetEnvironmentVariable("EfoSettings__EfoSubmissionTable", "develop-efo-EfoSubmissionTable-89KUH4J0IUB2");
                Environment.SetEnvironmentVariable("EfoSettings__ProcessLeadQueueUrl", "https://sqs.us-east-2.amazonaws.com/204118850905/develop-efo-ProcessLeadQueue-jf49qggUCG03");
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "");
                Environment.SetEnvironmentVariable("EfoSettings__EntryPayloadInSeconds", "900");
                //Environment.SetEnvironmentVariable("EfoSettings__STWordpressUrl", "https://softwaretrends.com/wp-json/");
                //Environment.SetEnvironmentVariable("EfoSettings__EGWordpressUrl", "https://theenterpriseguide.com/wp-json/");

                var settings = new CmsSiteListSettings()
                {
                    Sites = new List<CmsSettings>()
                    {
                        new CmsSettings
                        {
                            Id = 1,
                            WorkspaceId = 25,
                            SiteUrl = "https://softwaretrends.com",
                            SiteName = "SoftwareTrend",
                            ProcessLeadsListQueueUrl = "pre-prod-efo-ProcessLeadsListItemSTQueue-JjsVSQ6Q6V2j",
                            ProcessLeadsListDLQQueueUrl = "pre-prod-efo-ProcessLeadsListItemSTDLQ-hjcTKQA4KOYi",
                            ProcessAdestaEventQueueUrl = "pre-prod-efo-AdestraEventsSTQueue-lUY4qroMjuM4",
                            ProcessAdestaEventDLQQueueUrl = "pre-prod-efo-AdestraEventsSTDLQ-GeglHcinaaR7",
                            SaveLeadQueueUrl = "pre-prod-efo-SaveLeadSTQueue-DnACR9hLLr1K",
                            SaveLeadDLQQueueUrl = "pre-prod-efo-SaveLeadSTDLQ-eJN0w1hD4c8E",
                            ProcessLeadQueueUrl = "pre-prod-efo-ProcessLeadSTQueue-xahn11CoUoEN",
                            ProcessLeadDLQQueueUrl = "pre-prod-efo-ProcessLeadSTDLQ-ZqIkG70xQ4EZ"
                        },

                        new CmsSettings
                        {
                            Id = 2,
                            WorkspaceId = 26,
                            SiteUrl = "https://theenterpriseguide.com",
                            SiteName = "EnterpriseGuide",
                            ProcessLeadsListQueueUrl = "pre-prod-efo-ProcessLeadsListItemEGQueue-GwWggQqNEmAs",
                            ProcessLeadsListDLQQueueUrl = "pre-prod-efo-ProcessLeadsListItemEGDLQ-6EKOH0NDGfCJ",
                            ProcessAdestaEventQueueUrl = "pre-prod-efo-AdestraEventsEGQueue-r4kN6FpnRUmq",
                            ProcessAdestaEventDLQQueueUrl = "pre-prod-efo-AdestraEventsEGDLQ-KCEIIcCL6S85",
                            SaveLeadQueueUrl = "pre-prod-efo-SaveLeadEGQueue-9YUrG9HDbgEL",
                            SaveLeadDLQQueueUrl = "pre-prod-efo-SaveLeadEGDLQ-QlD5ux0WVuYl",
                            ProcessLeadQueueUrl = "pre-prod-efo-ProcessLeadEGQueue-x8a2ARlTBD9d",
                            ProcessLeadDLQQueueUrl = "pre-prod-efo-ProcessLeadEGDLQ-jOpIslNGizum"
                        },

                        new CmsSettings
                        {
                            Id = 3,
                            WorkspaceId = 27,
                            SiteUrl = "https://techtrendinsights.com",
                            SiteName = "TechTrendInsights",
                            ProcessLeadsListQueueUrl = "pre-prod-efo-ProcessLeadsListItemTTIQueue-7zhxyVV1bqbp",
                            ProcessLeadsListDLQQueueUrl = "pre-prod-efo-ProcessLeadsListItemTTIDLQ-N1EyK4kuDpoQ",
                            ProcessAdestaEventQueueUrl = "pre-prod-efo-AdestraEventsTTIQueue-3nFEy7dYaabu",
                            ProcessAdestaEventDLQQueueUrl = "pre-prod-efo-AdestraEventsTTIDLQ-SsnGyOhxRxCp",
                            SaveLeadQueueUrl = "pre-prod-efo-SaveLeadTTIQueue-CELU236gjmZZ",
                            SaveLeadDLQQueueUrl = "pre-prod-efo-SaveLeadTTIDLQ-LhiSkKj2Ce0h",
                            ProcessLeadQueueUrl = "pre-prod-efo-ProcessLeadTTIQueue-NexbpxM4sYDu",
                            ProcessLeadDLQQueueUrl = "pre-prod-efo-ProcessLeadTTIDLQ-M3VByDwIwd02"
                        }
                    }
                };

                var json = JsonConvert.SerializeObject(settings);

                var func = new Function();

                func.FunctionHandler(null, null);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }
    }
}
