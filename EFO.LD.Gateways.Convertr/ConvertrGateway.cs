using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Extensions;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Convertr;
using EFO.LD.Core.Models.ConvertrPublisher;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using Newtonsoft.Json;
using Polly;
using RestSharp;

namespace EFO.LD.Gateways.Convertr
{
    public class ConvertrGateway : IConvertrGateway
    {
        private readonly ConvertrSettings _convertrSettings;
        private readonly EfoSettings _efoSettings;

        private AuthModel _authModel = new AuthModel();
        private Dictionary<string, string> _authHeaders = new Dictionary<string, string>();

        private const string ENABLEDWPROUTE = "&enabled=true";

        public ConvertrGateway(EfoSettings efoSettings, ConvertrSettings convertrSettings)
        {
            _convertrSettings = convertrSettings;
            _efoSettings = efoSettings;
            AuthenticationModel = new AuthModel();
        }

        public AuthModel AuthenticationModel { get; set; }

        private AuthModel GetConvertrAuthModel()
        {
            var result = Policy.Handle<RestTimeoutException>()
                                      .WithRetryPolicy()
                                      .InvokeResiliently<AuthModel>(() =>
                                      {
                                          return WebApiHelper.PostRestUrlEncoded2<AuthModel>(_convertrSettings.BaseApiUrl, "/api/login", $"username={_convertrSettings.Username}&password={_convertrSettings.Password}");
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

            if (string.IsNullOrWhiteSpace(_efoSettings.ConvertrTokenSecretName))
                throw new Exception("ConvertrTokenSecretName setting is missing");

            Console.WriteLine($"Updating Convertr Token Secret. Name[{_efoSettings.ConvertrTokenSecretName}]");
            SecretManagerHelper.UpdateSecret(_efoSettings.ConvertrTokenSecretName, JsonConvert.SerializeObject(authTokenLite),_efoSettings).GetAwaiter().GetResult();

            return result;
        }

        private AuthModel GetConvertrAuthModelPublisher()
        {
            var result = Policy.Handle<RestTimeoutException>()
                                      .WithRetryPolicy()
                                      .InvokeResiliently<AuthModel>(() =>
                                      {
                                          return WebApiHelper.PostRestUrlEncoded2<AuthModel>(_convertrSettings.BaseApiUrl, "/api/login", $"username={_convertrSettings.PublisherUsername}&password={_convertrSettings.PublisherPassword}");
                                      });

            if (result == null)
            {
                throw new Exception("Failed to get convertr publisher access token");
            }

            var authTokenLite = new AuthModelLite
            {
                AccessToken = result.AccessToken,
                ExpiresIn = result.ExpiresIn
            };

            if (string.IsNullOrWhiteSpace(_efoSettings.ConvertrPublisherTokenSecretName))
                throw new Exception("ConvertrPublisherTokenSecretName setting is missing");

            Console.WriteLine($"Updating Convertr Publisher Token Secret. Name[{_efoSettings.ConvertrPublisherTokenSecretName}]");
            SecretManagerHelper.UpdateSecret(_efoSettings.ConvertrPublisherTokenSecretName, JsonConvert.SerializeObject(authTokenLite), _efoSettings).GetAwaiter().GetResult();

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

        public Dictionary<string, string> GenerateAuthHeadersPublisher(long expiresIn = 0, string token = null)
        {
            _authHeaders = new Dictionary<string, string>();

            if (!string.IsNullOrWhiteSpace(token) && expiresIn != 0)
            {
                DateTimeOffset dateTimeOffSet = DateTimeOffset.FromUnixTimeSeconds(expiresIn);
                var tokenExpires = dateTimeOffSet.DateTime;

                Console.WriteLine($"dateTime utc now:[{DateTime.UtcNow}], expires:[{tokenExpires}]");

                if (DateTime.UtcNow < tokenExpires)
                {
                    Console.WriteLine("used old publisher token");
                    _authHeaders.Add("Authorization", $"Bearer {token}");

                    AuthenticationModel.AccessToken = token;
                    AuthenticationModel.ExpiresIn = expiresIn;
                    return _authHeaders;
                }
                else
                {
                    Console.Write("generated new publisher token due to expiration.");

                    _authModel = GetConvertrAuthModelPublisher();
                    _authHeaders.Add("Authorization", $"Bearer {_authModel.AccessToken}");
                    AuthenticationModel.AccessToken = _authModel.AccessToken;
                    AuthenticationModel.ExpiresIn = _authModel.ExpiresIn;
                    return _authHeaders;
                }
            }

            Console.Write("generated new publisher token");
            _authModel = GetConvertrAuthModelPublisher();
            _authHeaders.Add("Authorization", $"Bearer {_authModel.AccessToken}");
            AuthenticationModel.AccessToken = _authModel.AccessToken;
            AuthenticationModel.ExpiresIn = _authModel.ExpiresIn;

            return _authHeaders;
        }

        private RestResponse GetRestData(string route)
        {
            var headers = new Dictionary<string, string>();

            var authModelLite = GetCurrentSecretAccessToken();

            if (authModelLite != null)
                headers = GenerateAuthHeaders(authModelLite.ExpiresIn, authModelLite.AccessToken);
            else
                headers = GenerateAuthHeaders();

            //headers = GenerateAuthHeaders(AuthenticationModel.ExpiresIn, AuthenticationModel.AccessToken);
            //headers.Add("Authorization", $"Bearer {_authModel.AccessToken}");

            var response = Policy
                          .Handle<RestTimeoutException>()
                          .WithRetryPolicy()
                          .InvokeResiliently<RestResponse>(() =>
                          {
                              return WebApiHelper.GetRestData(_convertrSettings.BaseApiUrl, route, headers);
                          });

            return response;
        }

        private T GetRestData<T>(string route, Dictionary<string, string> additionalHeaders = null)
        {
            var headers = new Dictionary<string, string>();

            var authModelLite = GetCurrentSecretAccessToken();

            if (authModelLite != null)
                headers = GenerateAuthHeaders(authModelLite.ExpiresIn, authModelLite.AccessToken);
            else
                headers = GenerateAuthHeaders();


            if (additionalHeaders != null && additionalHeaders.Count > 0)
            {
                foreach (var header in additionalHeaders)
                {
                    if (!headers.ContainsKey(header.Key))
                        headers.Add(header.Key, header.Value);
                }
            }

            var response = Policy
                          .Handle<RestTimeoutException>()
                          .WithRetryPolicy()
                          .InvokeResiliently<T>(() =>
                          {
                              return WebApiHelper.GetRestDataContent<T>(_convertrSettings.BaseApiUrl, route, headers);
                          });

            return response;
        }

        private int ExtractIdFromNavigation(string navigationLink)
        {
            int id;

            var last = navigationLink.Split('/').Last();

            if (int.TryParse(last, out id))
            {
                return id;
            }
            return 0;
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

        public string? GetLeadFileTemplate(int campaignId, int formId)
        {
            try
            {
                var response = GetRestData($"/campaign/{campaignId}/leads/import/downloadCSVTemplate?form={formId}");

                return response?.Content;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to retrieve lead file template CID[{campaignId}] FormId[{formId}]. Message:{ex.Message}. StackTrace :{ex.StackTrace}");
                throw;
            }
        }

        public AuthModelLite GetCurrentSecretAccessToken()
        {
            try
            {
                return SecretManagerHelper.GetAwsSecret<AuthModelLite>(_efoSettings.ConvertrTokenSecretName, _efoSettings).GetAwaiter().GetResult();
            }
            catch (Exception)
            {
                return null;
            }
        }

        public AuthModelLite GetCurrentPublisherSecretAccessToken()
        {
            try
            {
                return SecretManagerHelper.GetAwsSecret<AuthModelLite>(_efoSettings.ConvertrPublisherTokenSecretName, _efoSettings).GetAwaiter().GetResult();
            }
            catch (Exception)
            {
                return null;
            }
        }

        public List<Form> GetFormByCid(int cid)
        {
            try
            {
                var response = GetRestData($"/api/v4/form-campaigns?itemsPerPage=100&campaign.id={cid}");
                var formCampaignList = JsonConvert.DeserializeObject<List<FormCampaign>>(response.Content);

                var formList = formCampaignList.Select(fc =>
                {
                    //format of 'form' value is always like this "/api/v4/forms/12120". only extract the last part w/c is the ID
                    return new Form
                    {
                        Id = int.Parse(fc.Form.Split('/')[4].ToString())
                    };
                });

                return formList.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to retrieve forms by CID[{cid}]. Message:{ex.Message}. StackTrace :{ex.StackTrace}");
                throw;
            }
        }

        public List<PublisherFieldsModel> GetFields(int campaignId, int formId)
        {

            Console.WriteLine($"Getting fields for CID[{campaignId}]");

            // get from convertr
            var authModelLite = GetCurrentPublisherSecretAccessToken();
            var headers = new Dictionary<string, string>();

            if (authModelLite != null)
                headers = this.GenerateAuthHeadersPublisher(authModelLite.ExpiresIn, authModelLite.AccessToken);
            else
                headers = this.GenerateAuthHeadersPublisher();

            return Policy.Handle<RestTimeoutException>()
                                     .WithRetryPolicy()
                                     .InvokeResiliently<List<PublisherFieldsModel>>(() =>
                                     {
                                         return WebApiHelper.GetRestData<List<PublisherFieldsModel>>(_convertrSettings.BaseApiUrl, $"/api/v2.4/publisher/fields/{campaignId}", headers);
                                     });

        }

        public PublisherResponse UploadLead(Dictionary<string, string> leadsToUpload, int campaignId, int formId, string email)
        {
            // get from convertr
            var authModelLite = GetCurrentPublisherSecretAccessToken();
            var headers = new Dictionary<string, string>();

            if (authModelLite != null)
                headers = this.GenerateAuthHeadersPublisher(authModelLite.ExpiresIn, authModelLite.AccessToken);
            else
                headers = this.GenerateAuthHeadersPublisher();

            Console.WriteLine($"field count:[{leadsToUpload.Count}]");
            Console.WriteLine(JsonConvert.SerializeObject(leadsToUpload));

            Console.WriteLine($"Uploading leads to convertr[{_convertrSettings.BaseApiUrl}/api/v2.4/publisher/{_convertrSettings.PublisherId}/forms/{formId}/campaign/{campaignId}/leads]. campaignid[{campaignId}], formId[{formId}], email[{email}]");

            var result = Policy.Handle<RestTimeoutException>()
                                     .WithRetryPolicy()
                                     .InvokeResiliently<PublisherResponse>(() =>
                                     {
                                         return WebApiHelper.PostRestUrlEncoded<PublisherResponse>(_convertrSettings.BaseApiUrl,
                                             $"/api/v2.4/publisher/{_convertrSettings.PublisherId}/forms/{formId}/campaign/{campaignId}/leads", leadsToUpload, headers);
                                     });


            return result;
        }

        public List<LeadAutoUploadDto> GetLeadsAutoUpload(int campaignId)
        {
            var leads = new List<LeadAutoUploadDto>();
            var route = string.Empty;

            var additionalHeaders = new Dictionary<string, string>
            {
                { "Accept", "*/*" }
            };

            if(campaignId == 0)
                route = $"api/v4/campaigns?campaignPublishers.publisher.id[]={_convertrSettings.PublisherId}&status[]=active";
            else
                route = $"api/v4/campaigns?id[]={campaignId}&campaignPublishers.publisher.id[]={_convertrSettings.PublisherId}&status[]=active";           
            
            var result = GetRestData<HydraResponse<Campaign>>(route, additionalHeaders);

            leads = [.. result.Member
                //.Where(c => c.Id == campaignId)
                .Select(c => new LeadAutoUploadDto
                {
                    CampaignId = c.Id,
                    CampaignName = c.Name,
                    //TotalLeads = c.Statistics != null ? c.Statistics.TotalLeads : 0,
                    Valid = c.Statistics != null ? c.Statistics.ValidLeads : 0,
                    InValid = c.Statistics != null ? c.Statistics.InvalidLeads : 0,
                    CampaignStartDate = c.StartDate.ConvertToEasternTime(),
                    CampaignEndDate = c.EndDate.ConvertToEasternTime()

                })];

            return leads;
        }
    }
}
