using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFO.LD.Core.Extensions;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Convertr;
using EFO.LD.Core.Utils;
using Newtonsoft.Json;
using Polly;
using RestSharp;

namespace EFO.LD.Gateways.Convertr
{
    public class ConvertrGateway : IConvertrGateway
    {
        private readonly IConvertrSettings _settings;
        private readonly IContentHubSettings _contentHubSettings;

        private AuthModel _authModel = new AuthModel();
        private Dictionary<string, string> _authHeaders = new Dictionary<string, string>();

        private const string ENABLEDWPROUTE = "&enabled=true";

        public ConvertrGateway(IConvertrSettings convertrSettings, IContentHubSettings contentHubSettings)
        {
            _settings = convertrSettings;
            _contentHubSettings = contentHubSettings;
            AuthenticationModel = new AuthModel();
        }

        public AuthModel AuthenticationModel { get; set; }

        private AuthModel GetConvertrAuthModel()
        {
            var result = Policy.Handle<RestTimeoutException>()
                                      .WithRetryPolicy()
                                      .InvokeResiliently<AuthModel>(() =>
                                      {
                                          return WebApiHelper.PostRestUrlEncoded2<AuthModel>(_settings.BaseApiUrl, "/api/login", $"username={_settings.Username}&password={_settings.Password}");
                                      });

            if (result == null)
            {
                throw new Exception("Failed to get convertr access token");
            }

            var authTokenLite = new AuthModelLite
            {
                AccessToken = result.AccessToken,
                ExpiresIn = result.ExpiresIn
            };

            if (string.IsNullOrWhiteSpace(_contentHubSettings.ConvertrTokenSecretName))
                throw new Exception("ConvertrTokenSecretName setting is missing");

            Console.WriteLine($"Updating Convertr Token Secret. Name[{_contentHubSettings.ConvertrTokenSecretName}]");
            SecretManagerHelper.UpdateSecret(_contentHubSettings.ConvertrTokenSecretName, JsonConvert.SerializeObject(authTokenLite)).GetAwaiter().GetResult();


            return result;
        }

        public Dictionary<string, string> GenerateAuthHeaders(long expiresIn = 0, string token = null)
        {
            _authHeaders = new Dictionary<string, string>();

            if (!string.IsNullOrWhiteSpace(token) && expiresIn != 0)
            {
                DateTimeOffset dateTimeOffSet = DateTimeOffset.FromUnixTimeSeconds(expiresIn);
                var tokenExpires = dateTimeOffSet.DateTime;

                Console.WriteLine($"dateTime utc now:[{DateTime.UtcNow}], expires:[{tokenExpires}]");

                if (DateTime.UtcNow < tokenExpires)
                {
                    Console.WriteLine("used old token");
                    _authHeaders.Add("Authorization", $"Bearer {token}");

                    AuthenticationModel.AccessToken = token;
                    AuthenticationModel.ExpiresIn = expiresIn;
                    return _authHeaders;
                }
                else
                {
                    Console.Write("generated new token due to expiration.");

                    _authModel = GetConvertrAuthModel();
                    _authHeaders.Add("Authorization", $"Bearer {_authModel.AccessToken}");
                    AuthenticationModel.AccessToken = _authModel.AccessToken;
                    AuthenticationModel.ExpiresIn = _authModel.ExpiresIn;
                    return _authHeaders;
                }
            }

            Console.Write("generated new token");
            _authModel = GetConvertrAuthModel();
            _authHeaders.Add("Authorization", $"Bearer {_authModel.AccessToken}");
            AuthenticationModel.AccessToken = _authModel.AccessToken;
            AuthenticationModel.ExpiresIn = _authModel.ExpiresIn;

            return _authHeaders;
        }

        private RestResponse GetRestData(string route)
        {
            var headers = new Dictionary<string, string>();

            headers = GenerateAuthHeaders(this.AuthenticationModel.ExpiresIn, this.AuthenticationModel.AccessToken);
            //headers.Add("Authorization", $"Bearer {_authModel.AccessToken}");

            var response = Policy
                          .Handle<RestTimeoutException>()
                          .WithRetryPolicy()
                          .InvokeResiliently<RestResponse>(() =>
                          {
                              return WebApiHelper.GetRestData(_settings.BaseApiUrl, route, headers);
                          });

            return response;
        }

        public Form? GetForm(int id)
        {
            try
            {
                var response = GetRestData($"/api/v4/forms/{id}");
                
                if (response?.Content != null)
                {
                    return JsonConvert.DeserializeObject<Form>(response.Content);
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to retrieve form ID[{id}]. Message:{ex.Message}. StackTrace :{ex.StackTrace}");
                throw;
            }
        }
    }
}
