using log4net;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Threading.Tasks;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Lambda.Base
{

    public interface ISQSLambdaHandler : IHandler
    {
        Task Handle(SQSMessage record);
    }

    public abstract class BaseSQSLambdaHandler<TEvent> : ISQSLambdaHandler
    {
        //static readonly ILog _log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        //private int _instanceId;
        //IEventAPIGateway _eventAPIGateway;
        //string _connectionDetails = string.Empty;

        //public BaseSQSLambdaHandler(IEventAPIGateway eventAPIGateway)
        //{
        //    _eventAPIGateway = eventAPIGateway;
        //}

        public Task Handle(SQSMessage record)
        {
//            _instanceId = _log.GenerateInstanceId();
//            var message = JsonConvert.DeserializeObject<TEvent>(record.Body);

//            string body = record.Body;
//            var json = JObject.Parse(body);

//            string trackingId = ParseJson<string>(json, "wip_trackingId");
//            string client_trackingId = ParseJson<string>(json, "wip_client_trackingId");
//            string rxId = ParseJson<string>(json, "wip_rxId");
//            string source = ParseJson<string>(json, "wip_source");
//            string eventTemplate = ParseJson<string>(json, "wip_eventTemplate");
//            string receivedOn = ParseJson<string>(json, "wip_receivedOn");
//            string routedOn = ParseJson<string>(json, "wip_routedOn");

//            string appName = XrayUtils.GetAppName(this.GetType());

//            XrayUtils.AddXRayAnnotation("wip_trackingId", trackingId);
//            XrayUtils.AddXRayAnnotation("wip_client_trackingId", client_trackingId);
//            XrayUtils.AddXRayAnnotation("wip_rxId", rxId);
//            XrayUtils.AddXRayAnnotation("wip_source", source);
//            XrayUtils.AddXRayAnnotation("wip_eventTemplate", eventTemplate);
//            XrayUtils.AddXRayAnnotation("wip_receivedOn", receivedOn);
//            XrayUtils.AddXRayAnnotation("wip_routedOn", routedOn);
//            XrayUtils.AddXRayAnnotation("application", "PX");
//            XrayUtils.AddXRayAnnotation("application_service", appName);

//            XrayUtils.AddXRayMetaData("wip_trackingId", trackingId);
//            XrayUtils.AddXRayMetaData("wip_client_trackingId", client_trackingId);
//            XrayUtils.AddXRayMetaData("wip_rxId", rxId);
//            XrayUtils.AddXRayMetaData("wip_source", source);
//            XrayUtils.AddXRayMetaData("wip_eventTemplate", eventTemplate);
//            XrayUtils.AddXRayMetaData("wip_receivedOn", receivedOn);
//            XrayUtils.AddXRayMetaData("wip_routedOn", routedOn);
//            XrayUtils.AddXRayMetaData("application", "PX");
//            XrayUtils.AddXRayMetaData("application_service", appName);

//            var metadata = RecordMetadataKeysWithTrackingId(json, trackingId);

//            _log.LogInfo(_instanceId, source, $"wip_trackingId: {trackingId}");
//            _log.LogInfo(_instanceId, source, $"wip_client_trackingId: {client_trackingId}");
//            _log.LogInfo(_instanceId, source, $"wip_rxId: {rxId}");
//            _log.LogInfo(_instanceId, source, $"wip_source: {source}");
//            _log.LogInfo(_instanceId, source, $"wip_eventTemplate: {eventTemplate}");
//            _log.LogInfo(_instanceId, source, $"wip_receivedOn: {receivedOn}");
//            _log.LogInfo(_instanceId, source, $"wip_routedOn: {routedOn}");

//            bool success = false;
//            string uriReference = $"app://{appName.ToLower()}";

//            bool lockMessage = true;
//#if DEBUG
//            lockMessage = false;
//#endif


//            try
//            {
//                RuleExecutionModel executionModel = null;
//                if (lockMessage)
//                {
//                    executionModel = _eventAPIGateway.AquireRuleExecutionModelLock(rxId, _connectionDetails).GetAwaiter().GetResult();
//                }
                
//                if (!lockMessage || executionModel != null)
//                {
//                    if (lockMessage)
//                    {
//                        _log.Debug($"Lock Acquired. RxId: {executionModel.ID} Status:{executionModel.Status}");
//                    }

//                    TracingMetricUtils.TraceActionAndTrackDuration(actionName:nameof(OnHandle), 
//                          () => OnHandle(message),
//                          metricName: MetricConstants.HANDLER_DURATION
//                    );

//                    success = true;
//                    OnHandleCompleted(message);

//                    if (lockMessage)
//                    {
//                        _eventAPIGateway.UpdateRuleExecutionStatus(rxId, RuleExecutionStatus.Completed, _connectionDetails).GetAwaiter().GetResult();
//                    }
                    

//                    MetricUtils.RecordCounter(MetricConstants.HANDLER_PROCESS_COMPLETED);
//                }
//                else
//                {
//                    _log.Debug($"Lock not Acquired. RxId: {rxId} at: {_connectionDetails}");
//                }

//            }
//            catch (Exception ex)
//            {
//                success = false;
//                MetricUtils.RecordCounter(MetricConstants.UNHANDLED_ERROR, metadata);
//                if (lockMessage)
//                {
//                    _eventAPIGateway.UpdateRuleExecutionStatus(rxId, RuleExecutionStatus.Failed, ex.ToString()).GetAwaiter().GetResult();
//                }
//                throw;
//            }
//            finally
//            {
//                var request = new Dictionary<string, object>
//                {
//                    ["url"] = uriReference
//                };
//                AddHTTPInformation("request", request);

//                var response = new Dictionary<string, object>
//                {
//                    ["status"] = success ? 200 : 500
//                };
//                AddHTTPInformation("response", response);
//            }

            return Task.CompletedTask;
        }

        //public static void AddHTTPInformation(string key, Dictionary<string, object> value)
        //{
        //    if (XrayUtils.IsTracingEnabled())
        //    {
        //        var recorder = AWSXRayRecorder.Instance;
        //        recorder.AddHttpInformation(key, value);
        //    }
        //}

        //public virtual void OnHandleCompleted(TEvent message)
        //{

        //}

        //private string FindKey(JObject details, string keyPath)
        //{
        //    string kl = keyPath.ToLower();

        //    foreach (var prop in details.Properties())
        //    {
        //        if (prop.Name.ToLower() == kl)
        //        {
        //            return details.Value<string>(prop.Name);
        //        }
        //    }

        //    return string.Empty;
        //}

        //protected virtual Dictionary<string, string> RecordMetadataKeysWithTrackingId(JObject json, string trackingId)
        //{
        //    var eventType = typeof(TEvent);
        //    var props = eventType.GetProperties()
        //                    .Where(p => p.GetCustomAttribute<MetadataAttribute>() != null)
        //                    .ToList();

        //    var metadata = new Dictionary<string, string>();
        //    metadata.Add("wip_trackingId", trackingId);
        //    foreach (var prop in props)
        //    {
        //        string keyValue = FindKey(json, prop.Name);
        //        keyValue = string.IsNullOrEmpty(keyValue) ? string.Empty : keyValue;
        //        string propName = prop.Name.ToLower();
        //        metadata.Add(propName, keyValue);
        //    }

        //    foreach(var data in metadata)
        //    {
        //        XrayUtils.AddXRayAnnotation(data.Key, data.Value);
        //        XrayUtils.AddXRayMetaData(data.Key, data.Value);
        //    }

        //    MetricUtils.RecordCounter(MetricConstants.HANDLER_METADATA, metadata);

        //    return metadata;
        //}

        //public abstract void OnHandle(TEvent message);

        //private TReturn ParseJson<TReturn>(JObject json, string path)
        //{
        //    var token = json.SelectToken(path);
        //    if (token != null)
        //    {
        //        return token.Value<TReturn>();
        //    }

        //    return default(TReturn);
        //}

        //private void DetermineConnectionDetails()
        //{
        //    string hostName = Dns.GetHostName(); // get container id
        //    var ipAddr = Dns.GetHostEntry(hostName).AddressList.FirstOrDefault(x => x.AddressFamily == AddressFamily.InterNetwork);
        //    string ip = "N/A";
        //    if (ipAddr != null)
        //    {
        //        ip = ipAddr.ToString();
        //    }
        //    _connectionDetails = $"Worker Client on host:{hostName} ip:{ip}";

        //    Console.WriteLine(_connectionDetails);
        //}
    }
}
