using Amazon;
using Amazon.Lambda.Core;
using Amazon.S3;
using Amazon.SQS;
using Amazon.SQS.Model;
using AutoMapper;
using DSG.Analaytics.Gateways.WordPress;
using EFO.LD.Core.Constants;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models.Adestra;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Gateways.Adestra;
using EFO.LD.Lambda.Base;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using EFO.LD.Repositories.EntityFramework.Repositories;
using Newtonsoft.Json;
using PostmarkDotNet.Model;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Handlers.LeadsListCrawler
{
    public interface ILeadsListItemsHandler : IHandler
    {
        Task Handle(Func<string, string> resetAlarm);
    }

    public class LeadsListCrawlerHandler : ILeadsListItemsHandler
    {
        AmazonSQSClient _client;
        IMapper _mapper;
        EfoSettings _efoSettings;
        ICmsSiteListSettings _siteListSettings;
        IAdestraGateway _adestraGateway;
        IWordPressGateway _wordPressGateway;
        IAdestraRepository _adestraRepository;
        ISQSPublisher _sqsPublisher;
        IAdestraService _adestraService;

        public LeadsListCrawlerHandler(
            IMapper mapper,
            EfoSettings efoSettings,
            ICmsSiteListSettings siteListSettings,
            IAdestraGateway adestraGateway,
            IWordPressGateway wordPressGateway,
            IAdestraRepository adestraRepository,
            ISQSPublisher sqsPublisher,
            IAdestraService adestraService)
        {
            _mapper = mapper;
            _efoSettings = efoSettings;
            _siteListSettings = siteListSettings;
            _adestraGateway = adestraGateway;
            _wordPressGateway = wordPressGateway;
            _adestraRepository = adestraRepository;
            _sqsPublisher = sqsPublisher;
            _adestraService = adestraService;

            var region = RegionEndpoint.GetBySystemName(_efoSettings.AWSRegion);

            if (!string.IsNullOrWhiteSpace(_efoSettings.AccessKey) && !string.IsNullOrWhiteSpace(_efoSettings.SecretKey) && !string.IsNullOrEmpty(_efoSettings.SessionToken))
            {
                _client = new AmazonSQSClient(_efoSettings.AccessKey, _efoSettings.SecretKey, _efoSettings.SessionToken, region);
            }
            else
            {
                _client = new AmazonSQSClient(region);
            }
        }

        public Task Handle(Func<string, string> resetAlarm)
        {
            Stopwatch stopWatch = new Stopwatch();
            stopWatch.Start();

            Console.WriteLine($"Initializing adestra leads list crawler");

            try
            {
                MetricUtils.TrackDuration(
                MetricConstants.AdestraLeadsListCrawler.PROCESS_LEADS_LIST_CRAWLER_DURATION,
                async () =>
                {

                    // TODO: crawl db and check if record count is updated send it to sqs

                    //var queueUrl = _siteListSettings.Sites.FirstOrDefault(s => s.WorkspaceId == message.WorkspaceId).ProcessLeadsListQueueUrl;
                    
                });
            }
            catch (Exception ex)
            {
                MetricUtils.RecordCounter(MetricConstants.AdestraLeadsListCrawler.PROCESS_LEADS_LIST_CRAWLER_ERROR_COUNT);
                Console.WriteLine($"Adestra leads list crawler - Error: {ex.Message} StackTrace: {ex.StackTrace} Source: {ex.Source}");

            }

            stopWatch.Stop();

            TimeSpan ts = stopWatch.Elapsed;

            // Format and display the TimeSpan value
            string elapsedTime = string.Format("{0:00}:{1:00}:{2:00}.{3:00}", ts.Hours, ts.Minutes, ts.Seconds, ts.Milliseconds / 10);

            Console.WriteLine($"Done processing adestra leads list crawler - {elapsedTime}");

            return Task.CompletedTask;
        }

    }
}
