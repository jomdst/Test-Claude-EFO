using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Utils;
using EFO.LD.Core.Extensions;
using Polly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace EFO.LD.Service
{
    public class EmailManager : IEmailManager
    {
        private readonly IEventBridgePublisher _eventBridgePublisher;

        const string EMAIL_SUBJECT_PREFIX = "TEST ONLY";

        public EmailManager(IEventBridgePublisher eventBridgePublisher)
        {
            _eventBridgePublisher = eventBridgePublisher;
        }

        private SendEmailModel DetermineEmailSubject(SendEmailModel model)
        {
            string environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
            if (environment != "PROD")
            {
                if (string.IsNullOrEmpty(environment)) environment = "DEV";

                model.Subject = $"{EMAIL_SUBJECT_PREFIX} [{environment}]: {model.Subject}";
            }

            return model;
        }

        public void SendEmail(SendEmailModel model)
        {
            try
            {
                LogUtils.LogInfo($"{MethodBase.GetCurrentMethod().Name} is invoked...");

                model = DetermineEmailSubject(model);

                var result = Policy
                                .Handle<Exception>()
                                .WithRetryPolicy()
                                .InvokeResiliently<bool>(() =>
                                {
                                    var req = new PublishEventRequest();
                                    string payload = string.Empty;
                                    string serialized = JsonConvert.SerializeObject(model);

                                    LogUtils.LogInfo($"{MethodBase.GetCurrentMethod().Name} Serialized Payload: {serialized}");

                                    req.Entries.Add(new PublishEventRequestEntry()
                                    {
                                        Detail = serialized
                                    });

                                    _eventBridgePublisher.PublishEvent(req).GetAwaiter().GetResult();

                                    return true;
                                });
            }
            catch (Exception error)
            {
                LogUtils.LogERROR(error, MethodBase.GetCurrentMethod().Name);
            }
            finally
            {
                LogUtils.LogInfo($"{MethodBase.GetCurrentMethod().Name} is done.");
            }
        }
    }
}
