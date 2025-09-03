using EFO.LD.Core.Extensions;
using EFO.LD.Core.Models;
using GraphQL;
using GraphQL.Client.Http;
using GraphQL.Client.Serializer.Newtonsoft;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Utils
{
    public class WebApiHelper
    {
        private static int[] HttpStatusCodesWorthRetrying = { 500, 502, 503, 400 };
        private static int[] HttpStatusCodesTimeout = { 0, 408, 504, 429, 525, 502, 520 };
        private static int[] HttpStatusCodesUnAuthorized = { 401 };

        public static RestResponse PostRestJson(string baseUrl, string route, object jsonObject)
        {
            RestClient postClient = new RestClient(baseUrl);
            var postRequest = new RestRequest(route, Method.Post);
            postRequest.AddJsonBody(jsonObject);

            //postClient.BeginTrace(postRequest);
            RestResponse response = null;

            try
            {
                response = postClient.Execute(postRequest);
            }
            catch (Exception ex)
            {
                //postClient.TraceRecordException(ex);
                throw;
            }
            finally
            {
                // postClient.EndTrace();
            }
            return response;
        }
      

        public static T PostRestJson<T>(string baseUrl, string route, object jsonObject, Dictionary<string, string> additionalHeaders = null, int timeoutInSeconds = 0)
        {
            T data = default(T);
            
            var request = new RestRequest(route, Method.Post);
            request.AddHeader("Content-Type", "application/json");
            request.AddJsonBody(jsonObject);

            if (additionalHeaders != null)
            {
                foreach (var header in additionalHeaders)
                    request.AddHeader(header.Key, header.Value);
            }

            RestClient client;
            //client.BeginTrace(request);

            if (timeoutInSeconds > 0) {
                //client.Options.Timeout = TimeSpan.FromSeconds(timeoutInSeconds * 1000);
                var options = new RestClientOptions(baseUrl)
                {
                    Timeout = TimeSpan.FromMilliseconds(timeoutInSeconds * 1000)
                };
                client = new RestClient(options);
            }
            else
                client = new RestClient(baseUrl);

            var response = client.Execute(request);

            try
            {
                //response.ProcessResponseTraced();
                ProcessResponse(response);

                if ((response.StatusCode != HttpStatusCode.OK) && (response.StatusCode != HttpStatusCode.Created))
                {
                    Console.WriteLine($"Status Code not OK: [{response.StatusCode}]");
                    if (response.ErrorException != null)
                        throw response.ErrorException;
                    else
                        throw new RestServerSideException((int)response.StatusCode, $"{response.StatusDescription}. StatusCode[{response.StatusCode}]", response.Content);
                }

                if (!string.IsNullOrWhiteSpace(response.Content))
                    data = JsonConvert.DeserializeObject<T>(response.Content);
            }
            catch (Exception ex)
            {
                //client.TraceRecordException(ex);

                if (!string.IsNullOrWhiteSpace(response.Content))
                {
                    try
                    {
                        data = JsonConvert.DeserializeObject<T>(response.Content);
                        return data;
                    }
                    catch (Exception)
                    { }
                    throw;
                }
                else
                    throw;

                throw;
            }
            finally
            {
                //client.EndTrace();
            }

            return data;
        }

        public static T DeleteRestJson<T>(string baseUrl, string route, object jsonObject, Dictionary<string, string> additionalHeaders = null, int timeoutInSeconds = 0)
        {
            T data = default(T);

            var request = new RestRequest(route, Method.Delete);
            request.AddHeader("Content-Type", "application/json");
            request.AddJsonBody(jsonObject);

            if (additionalHeaders != null)
            {
                foreach (var header in additionalHeaders)
                    request.AddHeader(header.Key, header.Value);
            }

            RestClient client;
            //client.BeginTrace(request);

            if (timeoutInSeconds > 0)
            {
                //client.Options.Timeout = TimeSpan.FromSeconds(timeoutInSeconds * 1000);
                var options = new RestClientOptions(baseUrl)
                {
                    Timeout = TimeSpan.FromMilliseconds(timeoutInSeconds * 1000)
                };
                client = new RestClient(options);
            }
            else
                client = new RestClient(baseUrl);

            var response = client.Execute(request);
            try
            {
                //response.ProcessResponseTraced();
                ProcessResponse(response);

                if (response.StatusCode == HttpStatusCode.Gone || response.StatusCode == HttpStatusCode.NoContent)
                    return data;

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    Console.WriteLine($"Status Code not OK: [{response.StatusCode}]");
                    if (response.ErrorException != null)
                        throw response.ErrorException;
                    else
                        throw new RestServerSideException((int)response.StatusCode, $"{response.StatusDescription}. StatusCode[{response.StatusCode}]", response.Content);
                }

                if (!string.IsNullOrWhiteSpace(response.Content))
                    data = JsonConvert.DeserializeObject<T>(response.Content);
            }
            catch (Exception ex)
            {
                //client.TraceRecordException(ex);

                if (!string.IsNullOrWhiteSpace(response.Content))
                {
                    try
                    {
                        data = JsonConvert.DeserializeObject<T>(response.Content);
                        return data;
                    }
                    catch (Exception)
                    { }

                    throw;
                }
                else
                    throw;
            }
            finally
            {
                //client.EndTrace();
            }

            return data;
        }

        public static T PostRestUrlEncoded2<T>(string baseUrl, string route, string parameters, Dictionary<string, string> additionalHeaders = null)
        {
            T data = default(T);

            var request = new RestRequest(route, Method.Post);
            request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            request.AddParameter("application/x-www-form-urlencoded", parameters, ParameterType.RequestBody);

            if (additionalHeaders != null)
            {
                foreach (var header in additionalHeaders)
                    request.AddHeader(header.Key, header.Value);
            }

            var client = new RestClient(baseUrl);
            //client.BeginTrace(request);

            var response = client.Execute(request);
            try
            {
                //response.ProcessResponseTraced();

                ProcessResponse(response);

                if (!string.IsNullOrWhiteSpace(response.Content))
                    data = JsonConvert.DeserializeObject<T>(response.Content);
            }
            catch (Exception ex)
            {
                //client.TraceRecordException(ex);
                throw;
            }
            finally
            {
                //client.EndTrace();
            }

            return data;
        }

        public static RestResponse GetRestData(string baseUrl, string route, Dictionary<string, string> additionalHeaders)
        {
            var request = new RestRequest(route, Method.Get);

            if (additionalHeaders != null)
            {
                foreach (var header in additionalHeaders)
                    request.AddHeader(header.Key, header.Value);
            }

            var client = new RestClient(baseUrl);
            //client.BeginTrace(request);

            var response = client.Execute(request);
            try
            {
                response.ProcessResponseTraced();
                ProcessResponse(response);

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    Console.WriteLine($"Status Code not OK: [{response.StatusCode}]");
                    if (response.ErrorException != null)
                        throw response.ErrorException;
                    else
                        throw new RestServerSideException((int)response.StatusCode, $"{response.StatusDescription}. StatusCode[{response.StatusCode}]", response.Content);
                }

                return response;
            }
            catch (Exception ex)
            {
                client.TraceRecordException(ex);
                throw;
            }
            finally
            {
                client.EndTrace();
            }

            // return response;
        }

        public static T PutRestJson<T>(string baseUrl, string route, object jsonObject, Dictionary<string, string> additionalHeaders = null, int timeoutInSeconds = 0)
        {
            T data = default(T);

            var request = new RestRequest(route, Method.Put);
            request.AddHeader("Content-Type", "application/json");
            request.AddJsonBody(jsonObject);

            if (additionalHeaders != null)
            {
                foreach (var header in additionalHeaders)
                    request.AddHeader(header.Key, header.Value);
            }

            RestClient client;
            //client.BeginTrace(request);

            if (timeoutInSeconds > 0)
            {
                //client.Options.Timeout = TimeSpan.FromSeconds(timeoutInSeconds * 1000);
                var options = new RestClientOptions(baseUrl)
                {
                    Timeout = TimeSpan.FromMilliseconds(timeoutInSeconds * 1000)
                };
                client = new RestClient(options);
            }
            else
                client = new RestClient(baseUrl);

            var response = client.Execute(request);

            try
            {
                //response.ProcessResponseTraced();
                ProcessResponse(response);

                if ((response.StatusCode != HttpStatusCode.OK) && (response.StatusCode != HttpStatusCode.Created))
                {
                    Console.WriteLine($"Status Code not OK: [{response.StatusCode}]");
                    if (response.ErrorException != null)
                        throw response.ErrorException;
                    else
                        throw new RestServerSideException((int)response.StatusCode, $"{response.StatusDescription}. StatusCode[{response.StatusCode}]", response.Content);
                }

                if (!string.IsNullOrWhiteSpace(response.Content))
                    data = JsonConvert.DeserializeObject<T>(response.Content);
            }
            catch (Exception ex)
            {
                //client.TraceRecordException(ex);

                if (!string.IsNullOrWhiteSpace(response.Content))
                {
                    try
                    {
                        data = JsonConvert.DeserializeObject<T>(response.Content);
                        return data;
                    }
                    catch (Exception)
                    { }
                    throw;
                }
                else
                    throw;

                throw;
            }
            finally
            {
                //client.EndTrace();
            }

            return data;
        }


        const int Timeout = 900000;            // 15 minutes
        const int ReadWriteTimeout = 900000;   // 15 minutes

        private static RestClient NewRestClient(string baseUrl)
        {
            return new RestClient(new RestClientOptions(baseUrl)
            {
                Timeout = TimeSpan.FromMilliseconds(Timeout)
            });
        }

        public static T GetRestData<T>(string baseUrl, string route, Dictionary<string, string> additionalHeaders, bool extendedTimeout = false)
        {
            T data = default(T);

            var request = new RestRequest(route, Method.Get);

            if (additionalHeaders != null)
            {
                foreach (var header in additionalHeaders)
                    request.AddHeader(header.Key, header.Value);
            }

            RestClient client = null;
            if (extendedTimeout)
            {
                client = NewRestClient(baseUrl);
            }
            else
            {
                client = new RestClient(baseUrl);
            }
            client.BeginTrace(request);

            var response = client.Execute(request);
            try
            {
               // response.ProcessResponseTraced();
                ProcessResponse(response);

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    Console.WriteLine($"Status Code not OK: [{response.StatusCode}]");
                    if (response.ErrorException != null)
                        throw response.ErrorException;
                    else
                        throw new RestServerSideException((int)response.StatusCode, response.StatusDescription, response.Content);
                }

                if (!string.IsNullOrWhiteSpace(response.Content))
                    data = JsonConvert.DeserializeObject<T>(response.Content);
            }
            catch (Exception ex)
            {
                //client.TraceRecordException(ex);
                throw;
            }
            finally
            {
                //client.EndTrace();
            }

            return data;
        }

        public static T GetRestData2<T>(string baseUrl, string route, Dictionary<string, string> additionalHeaders, bool extendedTimeout = false)
        {
            T data = default(T);

            var request = new RestRequest(route, Method.Get);

            if (additionalHeaders != null)
            {
                foreach (var header in additionalHeaders)
                    request.AddHeader(header.Key, header.Value);
            }

            RestClient client = null;
            if (extendedTimeout)
            {
                client = NewRestClient(baseUrl);
            }
            else
            {
                client = new RestClient(baseUrl);
            }
            //client.BeginTrace(request);

            var response = client.Execute(request);
            try
            {
                response.ProcessResponseTraced();

                ProcessResponse(response);

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    Console.WriteLine($"Status Code not OK: [{response.StatusCode}]");
                    if (response.ErrorException != null)
                        throw response.ErrorException;
                    else
                        throw new RestServerSideException((int)response.StatusCode, response.StatusDescription, response.Content);
                }

                if (!string.IsNullOrWhiteSpace(response.Content))
                    data = JsonConvert.DeserializeObject<T>(response.Content);
            }
            catch (Exception ex)
            {
                //client.TraceRecordException(ex);
                throw;
            }
            finally
            {
                //client.EndTrace();
            }

            return data;
        }

        public static T GetRestDataContent<T>(string baseUrl, string route, Dictionary<string, string> additionalHeaders, bool extendedTimeout = false)
        {
            T data = default(T);

            var request = new RestRequest(route, Method.Get);

            if (additionalHeaders != null)
            {
                foreach (var header in additionalHeaders)
                    request.AddHeader(header.Key, header.Value);
            }

            RestClient client = null;
            if (extendedTimeout)
            {
                client = NewRestClient(baseUrl);
            }
            else
            {
                client = new RestClient(baseUrl);
            }
            //client.BeginTrace(request);

            var response = client.Execute(request);
            try
            {
                //response.ProcessResponseTraced();

                ProcessResponse(response);

                if (response.StatusCode != HttpStatusCode.OK && response.StatusCode != HttpStatusCode.NotFound && response.StatusCode != HttpStatusCode.NoContent)
                {
                    Console.WriteLine($"Status Code not OK: [{response.StatusCode}]");
                    if (response.ErrorException != null)
                        throw response.ErrorException;
                    else
                        throw new RestServerSideException((int)response.StatusCode, response.StatusDescription, response.Content);
                }

                if(response.StatusCode != HttpStatusCode.NotFound && response.StatusCode != HttpStatusCode.NoContent)
                {
                    // NotFound and NoContent dont error out

                    if (!string.IsNullOrWhiteSpace(response.Content))
                        data = JsonConvert.DeserializeObject<T>(response.Content);
                }

            }
            catch (Exception ex)
            {
                //client.TraceRecordException(ex);
                throw;
            }
            finally
            {
                //client.EndTrace();
            }

            return data;
        }

        public static WebAPIResponseModel<T> GetRestDataWithResponseHeaders<T>(string baseUrl, string route, Dictionary<string, string> additionalHeaders, bool extendedTimeout = false)
        {
            var request = new RestRequest(route, Method.Get);
            var responseModel = new WebAPIResponseModel<T>();

            if (additionalHeaders != null)
            {
                foreach (var header in additionalHeaders)
                    request.AddHeader(header.Key, header.Value);
            }

            RestClient client = null;
            if (extendedTimeout)
            {
                client = NewRestClient(baseUrl);
            }
            else
            {
                client = new RestClient(baseUrl);
            }
            //client.BeginTrace(request);

            var response = client.Execute(request);
            try
            {
                response.ProcessResponseTraced();

                ProcessResponse(response);

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    Console.WriteLine($"Status Code not OK: [{response.StatusCode}]");
                    if (response.ErrorException != null)
                        throw response.ErrorException;
                    else
                        throw new RestServerSideException((int)response.StatusCode, response.StatusDescription, response.Content);
                }

                if (response.Headers != null)
                {
                    foreach (var header in response.Headers)
                    {
                        responseModel.Headers.Add(header.Name, header.Value.ToString());
                    }
                }

                if (!string.IsNullOrWhiteSpace(response.Content))
                    responseModel.Content = JsonConvert.DeserializeObject<T>(response.Content);

            }
            catch (Exception ex)
            {
                //client.TraceRecordException(ex);
                throw;
            }
            finally
            {
                // client.EndTrace();
            }

            return responseModel;
        }

        public static T PostRestUrlEncoded<T>(string baseUrl, string route, Dictionary<string, string> parameters, Dictionary<string, string> additionalHeaders = null)
        {
            T data = default(T);

            var request = new RestRequest(route, Method.Post);
            request.AddHeader("Content-Type", "application/x-www-form-urlencoded");

            if (parameters != null)
            {
                foreach (var item in parameters)
                    request.AddParameter(item.Key, item.Value);
            }

            if (additionalHeaders != null)
            {
                foreach (var header in additionalHeaders)
                    request.AddHeader(header.Key, header.Value);
            }

            var client = new RestClient(baseUrl);
            var response = client.Execute(request);

            try
            {
                ProcessResponseForPublisher(response);
                if (!string.IsNullOrWhiteSpace(response.Content))
                    data = JsonConvert.DeserializeObject<T>(response.Content);
            }
            catch (Exception ex)
            {
                throw;
            }

            return data;
        }

        private static void ProcessResponse(RestResponse response)
        {
            if (HttpStatusCodesTimeout.Contains((int)response.StatusCode) || HttpStatusCodesWorthRetrying.Contains((int)response.StatusCode))
            {
                throw new RestTimeoutException((int)response.StatusCode, response.ErrorMessage, response.ErrorException, response.Content);
            }
            else if (HttpStatusCodesUnAuthorized.Contains((int)response.StatusCode))
            {
                throw new RestUnAuthorizedException((int)response.StatusCode, response.ErrorMessage, response.ErrorException, response.Content);
            }
        }

        private static void ProcessResponse(int statusCode)
        {
            if (HttpStatusCodesWorthRetrying.Contains(statusCode))
            {
                throw new RestServerSideException(statusCode, string.Empty, new Exception("Non Restsharp web api call exception"), string.Empty);
            }
            else if (HttpStatusCodesTimeout.Contains(statusCode))
            {
                throw new RestTimeoutException(statusCode, string.Empty, new Exception("Non Restsharp web api call exception"), string.Empty);
            }
            else if (HttpStatusCodesUnAuthorized.Contains(statusCode))
            {
                throw new RestUnAuthorizedException(statusCode, string.Empty, new Exception("Non Restsharp web api call exception"), string.Empty);
            }
        }

        private static void ProcessResponseForPublisher(RestResponse response)
        {
            if (HttpStatusCodesTimeout.Contains((int)response.StatusCode) || HttpStatusCodesWorthRetrying.Contains((int)response.StatusCode))
            {
                //will not retry if the status code is 400. This is most probably validation error
                if (response.StatusCode == HttpStatusCode.BadRequest)
                {
                    return;
                }
                throw new RestTimeoutException((int)response.StatusCode, response.ErrorMessage, response.ErrorException, response.Content);
            }
            else if (HttpStatusCodesUnAuthorized.Contains((int)response.StatusCode))
            {
                throw new RestUnAuthorizedException((int)response.StatusCode, response.ErrorMessage, response.ErrorException, response.Content);
            }
        }
    }

    public class RestException : Exception
    {
        public int HttpCode { get; set; }
        public string Content { get; set; }

        public RestException(int code, string message, string content) : base(message)
        {
            this.HttpCode = code;
            this.Content = content;
        }

        public RestException(int code, string message, Exception detail, string content) : base(message, detail)
        {
            this.HttpCode = code;
            this.Content = content;
        }
    }

    public class RestServerSideException : RestException
    {
        public RestServerSideException(int code, string message, string content) : base(code, message, content)
        {
        }
        public RestServerSideException(int code, string message, Exception detail, string content) : base(code, message, detail, content)
        {

        }
    }

    public class RestTimeoutException : RestException
    {
        public RestTimeoutException(int code, string message, string content) : base(code, message, content)
        {
        }

        public RestTimeoutException(int code, string message, Exception detail, string content) : base(code, message, detail, content)
        {

        }
    }

    public class RestUnAuthorizedException : RestException
    {
        public RestUnAuthorizedException(int code, string message, string content) : base(code, message, content)
        {
        }

        public RestUnAuthorizedException(int code, string message, Exception detail, string content) : base(code, message, detail, content)
        {

        }
    }
}
