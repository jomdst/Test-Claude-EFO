using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Lambda.Base.Utils
{
	public class WebApiHelper
	{
		private static int[] HttpStatusCodesWorthRetrying = { 500, 502, 503, 400 };
		private static int[] HttpStatusCodesTimeout = { 0, 408, 504 };
		private static int[] HttpStatusCodesUnAuthorized = { 401 };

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
				//response.ProcessResponseTraced();
				ProcessResponse(response);

				if (response.StatusCode != HttpStatusCode.OK)
				{
					if (response.ErrorException != null)
						throw response.ErrorException;
					else
						throw new Exception(response.StatusDescription);
				}

				return response;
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

			// return response;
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
				// client.EndTrace();
			}

			return data;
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

                //if (response.StatusCode != HttpStatusCode.OK)
                //{
                //    if (response.ErrorException != null)
                //        throw response.ErrorException;
                //    else
                //        throw new Exception(response.StatusDescription);
                //}

                if (!string.IsNullOrWhiteSpace(response.Content))
                    data = JsonConvert.DeserializeObject<T>(response.Content);
            }
            catch (Exception ex)
            {
                //client.TraceRecordException(ex);

                if (!string.IsNullOrWhiteSpace(response.Content))
                {
                    data = JsonConvert.DeserializeObject<T>(response.Content);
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
            //client.BeginTrace(request);

            var response = client.Execute(request);
            try
            {
				ProcessResponse(response);

                if (response.StatusCode != HttpStatusCode.OK)
                {
                    if (response.ErrorException != null)
                        throw response.ErrorException;
                    else
                        throw new Exception(response.StatusDescription);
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

        const int Timeout = 900000;            // 15 minutes

		private static RestClient NewRestClient(string baseUrl)
		{
			return new RestClient(new RestClientOptions(baseUrl)
			{
				Timeout = TimeSpan.FromMilliseconds(Timeout)
			});
		}

        private static void ProcessResponse(RestResponse response)
		{
			if (HttpStatusCodesWorthRetrying.Contains((int)response.StatusCode))
			{
				throw new RestServerSideException((int)response.StatusCode, response.ErrorMessage, response.ErrorException, response.Content);
			}
			else if (HttpStatusCodesTimeout.Contains((int)response.StatusCode))
			{
				throw new RestTimeoutException((int)response.StatusCode, response.ErrorMessage, response.ErrorException, response.Content);
			}
			else if (HttpStatusCodesUnAuthorized.Contains((int)response.StatusCode))
			{
				throw new RestUnAuthorizedException((int)response.StatusCode, response.ErrorMessage, response.ErrorException, response.Content);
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
}
