using Amazon.XRay.Recorder.Core;
using Amazon.XRay.Recorder.Core.Exceptions;
using Amazon.XRay.Recorder.Core.Internal.Entities;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Extensions
{
    public static class WebApiRestTracerExtensions
    {
        private static bool CanTrace()
        {
            bool canTrace = false;

            try
            {
                if (AWSXRayRecorder.Instance == null || AWSXRayRecorder.Instance.IsTracingDisabled())
                {
                    canTrace = false;
                    return canTrace;
                }

                var entity = AWSXRayRecorder.Instance.TraceContext.GetEntity();
                canTrace = entity != null && entity.IsInProgress;
            }
            catch (Exception ex)
            {
                // Context missing strategy, not wrapped in BeginSegment or completed segment
                canTrace = false;
            }

            return canTrace;
        }

        public static void BeginTrace(this RestClient client, RestRequest request)
        {
            if (!CanTrace()) return;

            string fullUrl = $"{client.Options.BaseUrl}/{request.Resource}";
            var uri = new Uri(fullUrl);

            ProcessRequest(uri, request.Method.ToString(), (header) =>
            {
                request.AddHeader(TraceHeader.HeaderKey, header);
            });
        }

        public static void TraceRecordException(this RestClient client, Exception ex)
        {
            if (!CanTrace()) return;

            AWSXRayRecorder.Instance.AddException(ex);
        }

        public static void EndTrace(this RestClient client)
        {
            if (!CanTrace()) return;

            AWSXRayRecorder.Instance.EndSubsegment();
        }

        private static void ProcessRequest(Uri uri, string method, Action<string> addHeaderAction)
        {
            if (!CanTrace()) return;

            var recorder = AWSXRayRecorder.Instance;
            recorder.BeginSubsegment(uri.Host);
            recorder.SetNamespace("remote");

            var requestInformation = new Dictionary<string, object>
            {
                ["url"] = uri.AbsoluteUri,
                ["method"] = method
            };
            recorder.AddHttpInformation("request", requestInformation);

            try
            {
                if (TraceHeader.TryParse(recorder.GetEntity(), out var header))
                {
                    addHeaderAction(header.ToString());
                }
            }
            catch (EntityNotAvailableException e)
            {
                recorder.TraceContext.HandleEntityMissing(recorder, e, "Failed to get entity since it is not available in trace context while processing http request.");
            }
        }

        public static void ProcessResponseTraced(this RestResponse response)
        {
            ProcessResponse(response.StatusCode, response.ContentLength);
        }

        public static void ProcessResponse(HttpStatusCode httpStatusCode, long? contentLength)
        {
            if (!CanTrace()) return;

            var statusCode = (int)httpStatusCode;

            var responseInformation = new Dictionary<string, object> { ["status"] = statusCode };
            if (statusCode >= 400 && statusCode <= 499)
            {
                AWSXRayRecorder.Instance.MarkError();

                if (statusCode == 429)
                {
                    AWSXRayRecorder.Instance.MarkThrottle();
                }
            }
            else if (statusCode >= 500 && statusCode <= 599)
            {
                AWSXRayRecorder.Instance.MarkFault();
            }

            responseInformation["content_length"] = contentLength;
            AWSXRayRecorder.Instance.AddHttpInformation("response", responseInformation);
        }

        /*
        public static WebResponse GetResponseTraced(RestRequest request)
        {
            ProcessRequest(request);

            try
            {
                var response = (HttpWebResponse)request.GetResponse();
                ProcessResponse(response);
                return response;
            }
            catch (Exception e)
            {
                AWSXRayRecorder.Instance.AddException(e);

                if (e is WebException webException)
                {
                    var exceptionResponse = (HttpWebResponse)webException.Response;

                    if (exceptionResponse != null)
                    {
                        ProcessResponse(exceptionResponse);
                    }
                }

                throw;
            }

            finally
            {
                AWSXRayRecorder.Instance.EndSubsegment();
            }
        }
        */
    }
}
