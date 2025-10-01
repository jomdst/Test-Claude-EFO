using EFO.LD.Core.Dto;
using EFO.LD.Core.Extensions;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Base;
using EFO.LD.Core.Models.Convertr;
using EFO.LD.Core.Models.ConvertrPublisher;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Polly;
using RestSharp;
using System.Text.RegularExpressions;

namespace EFO.LD.Gateways.Convertr
{
    public class ConvertrGateway : IConvertrGateway
    {
        private readonly ConvertrSettings _convertrSettings;
        private readonly EfoSettings _efoSettings;

        private AuthModel _authModel = new AuthModel();
        private Dictionary<string, string> _authHeaders = new Dictionary<string, string>();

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
                headers = GenerateAuthHeadersPublisher(authModelLite.ExpiresIn, authModelLite.AccessToken);
            else
                headers = GenerateAuthHeadersPublisher();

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
                headers = GenerateAuthHeadersPublisher(authModelLite.ExpiresIn, authModelLite.AccessToken);
            else
                headers = GenerateAuthHeadersPublisher();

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

        public PaginatedResultModel<LeadModel> GetInvalidLeads(int campaignId, int page, int itemsPerPage)
        {
            string baseUrl = _convertrSettings.BaseApiUrl;

            // get from convertr
            var authModelLite = GetCurrentSecretAccessToken();
            var headers = new Dictionary<string, string>();

            if (authModelLite != null)
                headers = GenerateAuthHeaders(authModelLite.ExpiresIn, authModelLite.AccessToken);
            else
                headers = GenerateAuthHeaders();

            headers.Add("Accept", "*/*");

            string route = $"api/v4/leads?campaign.id={campaignId}&leadStatus.id=2&page={page}&itemsPerPage={itemsPerPage}";


            Console.WriteLine($"Started Getting leads. route[{route}]");

            var leadList = new PaginatedResultModel<LeadModel>();

            var leadsRaw = Policy
                          .Handle<RestTimeoutException>()
                          .WithRetryPolicy()
                          .InvokeResiliently<RestResponse>(() =>
                          {
                              return WebApiHelper.GetRestData(baseUrl, route, headers);
                          });

            var leadsObject = JObject.Parse(leadsRaw.Content);

            if (leadsObject["hydra:member"] != null)
            {
                var leadsArray = JArray.Parse(leadsObject["hydra:member"].ToString());

                if (!leadsArray.HasValues)
                    return new PaginatedResultModel<LeadModel>();

                var leads = leadsArray.Select((x) =>
                {
                    var createdAt = DateTime.Parse(x["createdTs"].ToString());
                    var createdAtConverted = createdAt.ConvertToEasternTime();

                    var publisher = string.IsNullOrEmpty(x["publisher"]?.ToString()) ? new JObject() : JObject.Parse(x["publisher"].ToString());
                    var campaign = string.IsNullOrEmpty(x["campaign"]?.ToString()) ? new JObject() : JObject.Parse(x["campaign"].ToString());
                    var advertiser = publisher.HasValues ? (string.IsNullOrEmpty(campaign["advertiser"]?.ToString()) ? new JObject() : JObject.Parse(campaign["advertiser"].ToString())) : new JObject();

                    return new LeadModel
                    {
                        LeadId = long.Parse(x["id"].ToString()),
                        CreatedAt = createdAtConverted,
                        Publisher = publisher.HasValues ? publisher["name"].ToString().Trim() : "",
                        PublisherId = publisher.HasValues ? int.Parse(publisher["id"].ToString()) : 0,
                        FirstName = x["firstName"].ToString(),
                        LastName = x["lastName"].ToString(),
                        Email = x["email"].ToString(),
                        PostCode = x["postcode"].ToString(),
                        Advertiser = advertiser.HasValues ? advertiser["name"].ToString().Trim() : "",
                        AdvertiserId = advertiser.HasValues ? int.Parse(advertiser["id"].ToString()) : 0,
                        CampaignId = campaign.HasValues ? int.Parse(campaign["id"].ToString()) : 0,
                        CampaignName = campaign.HasValues ? campaign["name"].ToString().Trim() : "",
                        QAFlags = "",
                        InvalidReasons = ""
                    };
                });

                leadList.Items = leads;
            }

            leadList.TotalCount = int.Parse(leadsObject["hydra:totalItems"].ToString());

            return leadList;
        }

        public PaginatedResultModel<ProcessorJobLeadModel> GetProcessorJobLeads(string queryString)
        {
            string route = $"api/v4/processr-job-leads?{queryString}";
            Console.WriteLine($"Started Getting leads. route[{route}]");

            string baseUrl = _convertrSettings.BaseApiUrl;

            // get from convertr
            var authModelLite = GetCurrentSecretAccessToken();
            var headers = new Dictionary<string, string>();

            if (authModelLite != null)
                headers = GenerateAuthHeaders(authModelLite.ExpiresIn, authModelLite.AccessToken);
            else
                headers = GenerateAuthHeaders();

            headers.Add("Accept", "*/*");

            var leadList = new PaginatedResultModel<ProcessorJobLeadModel>();

            var leadsRaw = Policy
                          .Handle<RestTimeoutException>()
                          .WithRetryPolicy()
                          .InvokeResiliently<RestResponse>(() =>
                          {
                              return WebApiHelper.GetRestData(baseUrl, route, headers);
                          });

            var leadsObject = JObject.Parse(leadsRaw.Content);

            if (leadsObject["hydra:member"] != null)
            {
                var leadsArray = JArray.Parse(leadsObject["hydra:member"].ToString());

                if (!leadsArray.HasValues)
                    return new PaginatedResultModel<ProcessorJobLeadModel>();

                var leads = leadsArray.Select((x) =>
                {
                    var createdAt = DateTime.Parse(x["createdTs"].ToString());
                    var createdAtConverted = createdAt.ConvertToEasternTime();

                    var campaignJob = JObject.Parse(x["campaignJob"].ToString());
                    var processrJob = campaignJob.HasValues ? JObject.Parse(campaignJob["processrJob"].ToString()) : null;

                    return new ProcessorJobLeadModel
                    {
                        ProcessorJobLeadId = long.Parse(x["id"].ToString()),
                        CreatedTs = createdAtConverted,
                        LeadId = ExtractIdFromNavigationLong(x["lead"].ToString()),
                        Message = x["message"].ToString(), 
                        CampaignId = campaignJob.HasValues ? ExtractIdFromNavigationLong(campaignJob["campaign"].ToString()) : 0,
                        ProcessorJobId = processrJob.HasValues ? int.Parse(processrJob["id"].ToString()) : 0,
                        CampaignJobLabel = campaignJob.HasValues ? campaignJob["label"].ToString().Trim() : ""
                    };
                });

                leadList.Items = leads;
            }

            leadList.TotalCount = int.Parse(leadsObject["hydra:totalItems"].ToString());

            //get last page
            leadList.LastPaginationToken = string.Empty;
            if (leadsObject["hydra:view"] != null && leadsObject["hydra:view"]["hydra:last"] != null)
            {
                var lastPageLink = leadsObject["hydra:view"]["hydra:last"].ToString();
                var lastPage = ExtractPageFromNavigation(lastPageLink);
                if (!string.IsNullOrWhiteSpace(lastPage))
                    leadList.LastPaginationToken = lastPage;
            }            

            return leadList;
        }

        public PaginatedResultModel<ProcessorJobLeadModel> GetProcessorJobLeads(int page, int itemsPerPage)
        {
            string queryString = $"page={page}&itemsPerPage={itemsPerPage}&passed=0";

            return GetProcessorJobLeads(queryString);
        }

        public PaginatedResultModel<ProcessorJobLeadModel> GetProcessorJobLeadsByLeadId(long leadId, int page, int itemsPerPage)
        {
            string queryString = $"lead.id={leadId}&page={page}&itemsPerPage={itemsPerPage}&passed=0";

            return GetProcessorJobLeads(queryString);
        }

        public PaginatedResultModel<ProcessorJobLeadModel> GetProcessorJobLeadsByLeadId(List<long> leadIds, int page, int itemsPerPage)
        {
            string queryString = $"page={page}&itemsPerPage={itemsPerPage}&passed=0";

            if (leadIds == null || leadIds.Count == 0)
                return new PaginatedResultModel<ProcessorJobLeadModel>();

            foreach (var leadId in leadIds) {
                queryString += $"&lead.id[]={leadId}";
            }

            return GetProcessorJobLeads(queryString);
        }

        private int ExtractIdFromNavigationInt(string navigationLink)
        {
            int id;

            var last = navigationLink.Split('/').Last();

            if (int.TryParse(last, out id))
            {
                return id;
            }

            return 0;
        }

        private long ExtractIdFromNavigationLong(string navigationLink)
        {
            long id;

            var last = navigationLink.Split('/').Last();

            if (long.TryParse(last, out id))
            {
                return id;
            }
            return 0;
        }

        private string ExtractPageFromNavigation(string navigationLink)
        {
            var match = Regex.Match(navigationLink, @"[?&]page=(\d+)", RegexOptions.IgnoreCase);
            if (match.Success)
            {
                return match.Groups[1].Value;                
            }

            return string.Empty;
        }
    }
}
