using DSG.Analaytics.Gateways.WordPress;
using EFO.LD.Core.Constants;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models.Adestra;
using EFO.LD.Core.Settings;
using EFO.LD.Gateways.Adestra;
using EFO.LD.Lambda.Base;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Handlers.AdestraDistributor.Handlers
{
    public interface IAdestraDistributorHandler : IHandler
    {
        Task Handle(Func<string, string> resetAlarm);
    }

    public class AdestraDistributorHandler : IAdestraDistributorHandler
    {
        EfoSettings _efoSettings;
        ICmsSiteListSettings _siteListSettings;
        IAdestraGateway _adestraGateway;
        IWordPressGateway _wordPressGateway;
        IAdestraRepository _adestraRepository;
        ISQSPublisher _sqsPublisher;
        IAdestraService _adestraService;

        public AdestraDistributorHandler(
            EfoSettings efoSettings,
            ICmsSiteListSettings siteListSettings,
            IAdestraGateway adestraGateway,
            IWordPressGateway wordPressGateway,
            IAdestraRepository adestraRepository,
            ISQSPublisher sqsPublisher,
            IAdestraService adestraService)
        {
            _efoSettings = efoSettings;
            _siteListSettings = siteListSettings;
            _adestraGateway = adestraGateway;
            _wordPressGateway = wordPressGateway;
            _adestraRepository = adestraRepository;
            _sqsPublisher = sqsPublisher;
            _adestraService = adestraService;
        }

        public Task Handle(Func<string, string> resetAlarm)
        {
            Stopwatch stopWatch = new Stopwatch();
            stopWatch.Start();

            Console.WriteLine($"Initializing Adestra Handler");

            var adestraConfig = _adestraRepository.GetLatestConfiguration();

            if (adestraConfig == null)
            {
                Console.WriteLine($"Create new adestra configuration");
            }

            // Check workspace query in the database
            var workspace = _adestraRepository.GetAllWorkspace();

            int take = 0;
            int skip = 0;
            int eventLastId = 0;
            int pageResult = 0;

            string site = string.Empty;
            string wordpressEndpoint = string.Empty;
            
            if (adestraConfig != null)
            {
                if (adestraConfig.PageResult == 250)
                {
                    take = 250;
                    skip = 0;
                }
                else
                {
                    take = 250;
                    skip = adestraConfig.PageResult;
                }

                var adestraPayload = new AdestraEventStreamRequestModel()
                {
                    SearchTypes = new List<string>()
                    {
                        "click"
                    },
                    EventLastId = adestraConfig.EventLastId,
                    PageSize = 250
                };

                Console.WriteLine($"API Call Adestra Events");

                var events = _adestraGateway.GetEventStream(adestraPayload);

                Console.WriteLine($"EventLastId: {adestraConfig.EventLastId} Take: {take} Skip: {skip}");

                if (events.Events.Any())
                {
                    pageResult = events.Events.Count();

                    events.Events = events.Events.Take(take).Skip(skip);

                    // set the last id of the result to use for the next api call
                    if(events.Events.Any())
                    {
                        eventLastId = events.Events.LastOrDefault().Id;
                    }

                    var listOfValidUrl = new List<string>()
                    { 
                        SiteConstants.ST,
                        SiteConstants.EG,
                        SiteConstants.TTI
                    };

                    // filter those with legit url
                    events.Events = events.Events.Where(w => !w.LinkUrl.EndsWith("/") && listOfValidUrl.Any(a => w.LinkUrl.ToLower().Contains(a))).ToList();

                    Console.WriteLine($"Filter List with proper Link Url Total Result: {events.Events.Count()}");

                    foreach (var contact in events.Events)
                    {
                        int workspaceId = 0;

                        if (contact.LinkUrl.ToLower().Contains(SiteConstants.ST))
                        {
                            // Workspace Id ST = 25
                            workspaceId = (int)workspace.Where(w => w.SiteName.ToLower() == SiteConstants.ST).Select(s => s.WorkspaceId).FirstOrDefault();
                            site = SiteConstants.ST;
                            wordpressEndpoint = _efoSettings.STWordpressUrl;
                        }

                        if (contact.LinkUrl.ToLower().Contains(SiteConstants.EG))
                        {
                            // Workpsace Id EG = 26
                            workspaceId = (int)workspace.Where(w => w.SiteName.ToLower() == SiteConstants.EG).Select(s => s.WorkspaceId).FirstOrDefault();
                            site = SiteConstants.EG;
                            wordpressEndpoint = _efoSettings.EGWordpressUrl;
                        }

                        if (contact.LinkUrl.ToLower().Contains(SiteConstants.TTI))
                        {
                            // Workpsace Id TTI = 27
                            workspaceId = (int)workspace.Where(w => w.SiteName.ToLower() == SiteConstants.TTI).Select(s => s.WorkspaceId).FirstOrDefault();
                            site = SiteConstants.TTI;
                            wordpressEndpoint = _efoSettings.TTIWordpressUrl;
                        }

                        // send to sqs 
                        // launchId, contactId, workspaceId, siteUrl, wordpressEndpoint

                        var sqsPayload = new AdestraEntryModel()
                        {
                            Email = contact.Email,
                            ContactId = contact.ContactId,
                            LaunchId = contact.LaunchId,
                            LinkUrl = contact.LinkUrl,
                            WorkspaceId = workspaceId,
                            WordpressEndpoint = wordpressEndpoint
                        };

                        _adestraService.PublishAdestraEntry(sqsPayload).GetAwaiter().GetResult();

                        Console.WriteLine($"Successfully published to Adestra SQS Email: {sqsPayload.Email} ContactId: {sqsPayload.ContactId} LaunchId: {sqsPayload.LaunchId} WorkspaceId: {sqsPayload.WorkspaceId} LinkUrl: {sqsPayload.LinkUrl}");

                    }
                }

                // Add adestra configuration
                if (adestraConfig != null && pageResult != 0)
                {
                    var newConfig = new AdestraConfigurationDto();

                    if(pageResult == 250 && eventLastId > 0)
                    {
                        // page result equals 250 use the new last id of the events result
                        newConfig.EventLastId = eventLastId;
                    }
                    else
                    {
                        // page result is not equals 250 use the old event last id
                        newConfig.EventLastId = adestraConfig.EventLastId;
                    }

                    newConfig.Take = take;
                    newConfig.Skip = skip;
                    newConfig.PageResult = pageResult;
                    newConfig.JsonResult = JsonConvert.SerializeObject(events.Events);
                    newConfig.IsDeleted = false;

                    var config = _adestraRepository.CreateConfiguration(newConfig);

                    if (config != null)
                    {
                        // Success log
                        Console.WriteLine($"Successfully Added Adestra config");
                    }
                    else
                    {
                        // Error log
                        Console.WriteLine($"Failed Added Adestra config");
                    }
                }
            }

            stopWatch.Stop();

            TimeSpan ts = stopWatch.Elapsed;

            // Format and display the TimeSpan value
            string elapsedTime = String.Format("{0:00}:{1:00}:{2:00}.{3:00}", ts.Hours, ts.Minutes, ts.Seconds, ts.Milliseconds / 10);

            Console.WriteLine($"Done Processing Adestra Events: {elapsedTime}");

            return Task.CompletedTask;
        }
    }
}
