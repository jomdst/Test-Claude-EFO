using Amazon;
using EFO.LD.Core.Extensions;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Utils;
using Polly;
using System;
using Amazon;
using System.Threading.Tasks;
using Amazon.EventBridge;
using Amazon.EventBridge.Model;
using ResiliencyConstants = EFO.LD.Core.Extensions.ResiliencyConstants;
using EFO.LD.Core.Settings;

namespace EFO.LD.Service
{
    public class EventBridgePublisher : IEventBridgePublisher
    {
        private readonly AmazonEventBridgeClient _client;
        private readonly IEventBridgeSettings _settings;
        public EventBridgePublisher(IEventBridgeSettings settings)
        {
            _settings = settings;

            var region = RegionEndpoint.GetBySystemName(_settings.Region);

            if (!string.IsNullOrWhiteSpace(_settings.AccessKeyID) &&
                !string.IsNullOrWhiteSpace(_settings.SecretAccessKey))
            {
                _client = new AmazonEventBridgeClient(_settings.AccessKeyID, _settings.SecretAccessKey, _settings.SessionToken, region);
            }
            else
            {
                _client = new AmazonEventBridgeClient(region);
            }
        }

        public async Task<PublishEventResponse> PublishEvent(PublishEventRequest evnt)
        {
            var evRequest = new PutEventsRequest();
            foreach (var entry in evnt.Entries)
            {
                var evEntry = new PutEventsRequestEntry();
                evEntry.Detail = entry.Detail;
                evEntry.EventBusName = _settings.EventBusName;
                evEntry.DetailType = _settings.DetailType;
                evEntry.Source = _settings.Source;
                evEntry.Time = entry.Time;
                evRequest.Entries.Add(evEntry);
            }

            var response = await PublishEventCore(evRequest);

            return new PublishEventResponse();
        }

        private async Task<PutEventsResponse> PublishEventCore(PutEventsRequest evnt)
        {
            PutEventsResponse response = null;

            try
            {
                // we must ensure we publish the message
                var retryPolicy = Policy
                                    .Handle<Amazon.Runtime.Internal.HttpErrorResponseException>()
                                    .Or<InternalException>()
                                    .Or<ApplicationException>()
                                    .WaitAndRetryAsync(
                                        ResiliencyConstants.RetryCount,
                                        retryAttempt => TimeSpan.FromMilliseconds(ResiliencyConstants.RetryIntervalInMilliseconds * Math.Pow(ResiliencyConstants.ExponentialBackoff, retryAttempt)),
                                        (exception, timespan, retryCount, context) =>
                                        {
                                            Console.WriteLine($"Retrying - retry count:{retryCount}");
                                            Console.WriteLine("Error: " + exception.ToString());
                                        });

                await retryPolicy.ExecuteAsync(async () =>
                {

                    response = await _client.PutEventsAsync(evnt);
                    MetricUtils.RecordCounter(Metrics.EMAIL_PUBLISHED);

                    if (response.HttpStatusCode != System.Net.HttpStatusCode.OK)
                    {
                        throw new ApplicationException($"Undelivered message: statuscode{response.HttpStatusCode}");
                    }
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.ToString());
                throw;
            }

            return response;
        }
    }
}
