using Amazon.SQS.Model;
using Amazon.SQS;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFO.LD.Core.Settings;
using Amazon;

namespace EFO.LD.Service
{
    public class SQSPublisher : ISQSPublisher
    {
        private readonly EfoSettings _efoSettings;
        private readonly AmazonSQSClient _client;
        public SQSPublisher(EfoSettings efoSettings)
        {
            _efoSettings = efoSettings;

            var region = RegionEndpoint.GetBySystemName(_efoSettings.AWSRegion);

            if (!string.IsNullOrWhiteSpace(_efoSettings.AccessKey) && !string.IsNullOrWhiteSpace(_efoSettings.SecretKey))
            {
                _client = new AmazonSQSClient(_efoSettings.AccessKey, _efoSettings.SecretKey, _efoSettings.SessionToken, region);
            }
            else
            {
                _client = new AmazonSQSClient(region);
            }
        }

        public async Task<SendMessageResponse> PublishMessage(SendMessageRequest message)
        {
            try
            {
                var response = await _client.SendMessageAsync(message);
                return response;
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }
    }
}
