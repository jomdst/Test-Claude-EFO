using Amazon;
using Amazon.EventBridge;
using Amazon.EventBridge.Model;
using Amazon.Runtime.Internal.Endpoints.StandardLibrary;
using Amazon.Runtime.Internal.Transform;
using Amazon.SQS;
using Amazon.SQS.Model;
using AutoMapper;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DSG.Analaytics.Gateways.WordPress;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Enums;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.AutoUploadMockData;
using EFO.LD.Core.Models.Base;
using EFO.LD.Core.Models.Contact;
using EFO.LD.Core.Models.ConvertrLeadUpload;
using EFO.LD.Core.Models.ConvertrPublisher;
using EFO.LD.Core.Models.LeadDownloadedDetails;
using EFO.LD.Core.Models.SQS;
using EFO.LD.Core.Models.UploadedConvertr;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Gateways.ContentHub;
using EFO.LD.Gateways.Convertr;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using EFO.LD.Repositories.EntityFramework.Repositories;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PostmarkDotNet.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Row = DocumentFormat.OpenXml.Spreadsheet.Row;

namespace EFO.LD.Service
{
    public class EfoService : IEfoService
    {
        IMapper _mapper;
        AmazonSQSClient _client;
        private readonly EfoSettings _efoSettings;
        private readonly LeadFileSettings _leadFileSettings;
        private readonly ICmsSiteListSettings _siteListSettings;
        private readonly IWordPressGateway _wordPressGateway;
        private readonly IConvertrGateway _convertrGateway;
        private readonly IEfoSubmissionRepository _efoSubmissionRepository;
        private readonly ISQSPublisher _sqsPublisher;
        private readonly IAdestraRepository _adestraRepository;
        private readonly ILeadDownloadedDetailRepository _leadDownloadedDetailRepository;
        private readonly IContentHubGateway _contentHubGateway;

        public EfoService(
            EfoSettings efoSettings,
            LeadFileSettings leadFileSettings,
            ICmsSiteListSettings siteListSettings,
            IMapper mapper,
            IWordPressGateway wordPressGateway,
            IConvertrGateway convertrGateway,
            IEfoSubmissionRepository efoSubmissionRepository,
            ISQSPublisher sqsPublisher,
            IAdestraRepository adestraRepository,
            ILeadDownloadedDetailRepository leadDownloadedDetailRepository,
            IContentHubGateway contentHubGateway)
        {
            _mapper = mapper;
            _efoSettings = efoSettings;
            _leadFileSettings = leadFileSettings;
            _siteListSettings = siteListSettings;
            _wordPressGateway = wordPressGateway;
            _convertrGateway = convertrGateway;
            _efoSubmissionRepository = efoSubmissionRepository;
            _sqsPublisher = sqsPublisher;
            _adestraRepository = adestraRepository;
            _leadDownloadedDetailRepository = leadDownloadedDetailRepository;
            _contentHubGateway = contentHubGateway;

            var region = RegionEndpoint.GetBySystemName(_efoSettings.AWSRegion);

            if (!string.IsNullOrWhiteSpace(_efoSettings.AccessKey) && !string.IsNullOrWhiteSpace(_efoSettings.SecretKey) && !string.IsNullOrEmpty(_efoSettings.SessionToken))
            {
                _client = new AmazonSQSClient(_efoSettings.AccessKey, _efoSettings.SecretKey, _efoSettings.SessionToken, region);
            }
            else
            {
                _client = new AmazonSQSClient(region);
            }
        }

        public async Task<EFOSubmissionModel> GetEfoSubmission(GetEfoSubmissionRequestModel request)
        {
            try
            {
                var result = await _efoSubmissionRepository.GetEfoSubmission(request.CampaignId, request.FormId, request.Email);

                var response = _mapper.Map<EFOSubmissionModel>(result);

                if (response != null)
                {
                    if (!string.IsNullOrEmpty(response.SubmissionJsonResult))
                    {
                        response.Submission = JsonConvert.DeserializeObject(response.SubmissionJsonResult);
                    }

                    if (!string.IsNullOrEmpty(response.ContactJsonResult))
                    {
                        response.Contact = JsonConvert.DeserializeObject(response.ContactJsonResult);
                    }
                }

                return response;
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task<BaseChangeTrackedResponseModel<EFOSubmissionDto>> UpsertSubmission(EFOSubmissionDto dto)
        {
            try
            {
                var response = await _efoSubmissionRepository.UpsertSubmission(dto);

                return response;
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task<PaginatedResultModel<EFOSubmissionModel>> GetSubmissions(EfoSubmissionListRequestModel request)
        {
            try
            {
                return _mapper.Map<PaginatedResultModel<EFOSubmissionModel>>(await _efoSubmissionRepository.GetSubmissions(request));
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task<LeadFileTemplateModel> GetLeadFileTemplate(GetLeadFileTemplateRequestModel request)
        {
            try
            {
                var result = await _efoSubmissionRepository.GetLeadFileTemplate(request.CampaignId, request.FormId);

                return _mapper.Map<LeadFileTemplateModel>(result);
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task<BaseChangeTrackedResponseModel<LeadFileTemplateDto>> UpsertLeadFileTemplate(LeadFileTemplateDto dto)
        {
            try
            {
                return await _efoSubmissionRepository.UpsertLeadFileTemplate(dto);
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task DeleteAll()
        {
            try
            {
                await _efoSubmissionRepository.DeleteAll();
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex, "DeleteAll");
                throw;
            }
        }

        public JToken GetEntries(int sites, int timeInSeconds, int? campaignId)
        {
            JToken response = null;

            SitesEnum siteEnum = (SitesEnum)sites;

            if (campaignId.HasValue)
            {
                switch (siteEnum)
                {
                    case SitesEnum.ST:
                        {
                            Console.WriteLine($"API Endpoint: {_efoSettings.STWordpressUrl}");

                            response = _wordPressGateway.WordPressGet(_efoSettings.STWordpressUrl, $"formidable/v1/entries?time={timeInSeconds}&campaignid={campaignId.Value}");
                            break;
                        }
                    case SitesEnum.EG:
                        {
                            Console.WriteLine($"API Endpoint: {_efoSettings.EGWordpressUrl}");

                            response = _wordPressGateway.WordPressGet(_efoSettings.EGWordpressUrl, $"formidable/v1/entries?time={timeInSeconds}&campaignid={campaignId.Value}");
                            break;
                        }
                    case SitesEnum.TTI:
                        {
                            Console.WriteLine($"API Endpoint: {_efoSettings.TTIWordpressUrl}");

                            response = _wordPressGateway.WordPressGet(_efoSettings.TTIWordpressUrl, $"formidable/v1/entries?time={timeInSeconds}&campaignid={campaignId.Value}");
                            break;
                        }
                }
            }
            else
            {
                switch (siteEnum)
                {
                    case SitesEnum.ST:
                        {
                            Console.WriteLine($"API Endpoint: {_efoSettings.STWordpressUrl}");

                            response = _wordPressGateway.WordPressGet(_efoSettings.STWordpressUrl, $"formidable/v1/entries?time={timeInSeconds}");
                            break;
                        }
                    case SitesEnum.EG:
                        {
                            Console.WriteLine($"API Endpoint: {_efoSettings.EGWordpressUrl}");

                            response = _wordPressGateway.WordPressGet(_efoSettings.EGWordpressUrl, $"formidable/v1/entries?time={timeInSeconds}");
                            break;
                        }
                    case SitesEnum.TTI:
                        {
                            Console.WriteLine($"API Endpoint: {_efoSettings.TTIWordpressUrl}");

                            response = _wordPressGateway.WordPressGet(_efoSettings.TTIWordpressUrl, $"formidable/v1/entries?time={timeInSeconds}");
                            break;
                        }
                }
            }

            return response;
        }

        public void PublishSQSMessage(string queueUrl, string payload, string title)
        {
            try
            {
                var req = new SendMessageRequest()
                {
                    QueueUrl = queueUrl,
                    MessageBody = payload
                };

                LogUtils.LogInfo($"Publishing {title}: {payload}");
                _sqsPublisher.PublishMessage(req).GetAwaiter().GetResult();
                LogUtils.LogInfo($"Successfully published {title}.");
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task PublishSubmissionEntry(EFOSubmissionEntryModel submissionEntry)
        {
            PublishSQSMessage(_efoSettings.ProcessLeadQueueUrl, JsonConvert.SerializeObject(submissionEntry), "EFO submission entry");
        }

        #region Lead Processing
        private AuthModelLite GetCurrentSecretAccessToken()
        {
            try
            {
                return SecretManagerHelper.GetAwsSecret<AuthModelLite>(_efoSettings.ConvertrTokenSecretName).GetAwaiter().GetResult();
            }
            catch (Exception)
            {
                return null;
            }
        }

        public LeadFileTemplateModel ProcessLeadFileTemplate(int campaignId, int formId)
        {
            try
            {
                LeadFileTemplateModel response = null;

                // get lead file template
                LogUtils.LogInfo($"ProcessLeadFileTemplate CID[{campaignId}] FormID[{formId}] GetLeadFileTemplate");
                var leadFileTemplate = GetLeadFileTemplate(new GetLeadFileTemplateRequestModel { CampaignId = campaignId, FormId = formId }).GetAwaiter().GetResult();

                if (leadFileTemplate != null)
                {
                    LogUtils.LogInfo($"ProcessLeadFileTemplate CID[{campaignId}] FormID[{formId}] leadFileTemplate != null");
                    return leadFileTemplate;
                }

                LogUtils.LogInfo($"ProcessLeadFileTemplate CID[{campaignId}] FormID[{formId}] leadFileTemplate == null");

                var wpSettings = _adestraRepository.GetLatestWPSetting();

                // get wp settings and check if convertr is enabled
                if (wpSettings != null && wpSettings.IsConvertrEnabled.HasValue && wpSettings.IsConvertrEnabled.Value)
                {
                    LogUtils.LogInfo($"ProcessLeadFileTemplate Convertr is enabled");

                    // get from convertr
                    var authModelLite = GetCurrentSecretAccessToken();

                    if (authModelLite != null)
                        _convertrGateway.GenerateAuthHeaders(authModelLite.ExpiresIn, authModelLite.AccessToken);
                    else
                        _convertrGateway.GenerateAuthHeaders();

                    LogUtils.LogInfo($"ProcessLeadFileTemplate CID[{campaignId}] FormID[{formId}] _convertrGateway.GetLeadFileTemplate");
                    var fields = _convertrGateway.GetLeadFileTemplate(campaignId, formId);

                    if (!string.IsNullOrWhiteSpace(fields))
                    {
                        LogUtils.LogInfo($"ProcessLeadFileTemplate CID[{campaignId}] FormID[{formId}] UpsertLeadFileTemplate");
                        var result = UpsertLeadFileTemplate(new LeadFileTemplateDto
                        {
                            CampaignId = campaignId,
                            FormId = formId,
                            FieldListString = fields
                        }).GetAwaiter().GetResult();

                        response = _mapper.Map<LeadFileTemplateModel>(result.Data);
                    }
                    else
                    {
                        throw new Exception("Failed to retrieve lead file template.");
                    }
                }
                else
                {
                    LogUtils.LogInfo($"ProcessLeadFileTemplate No WP Setting or Convertr is disabled.");
                }

                return response;
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex, $"ProcessLeadFileTemplate CID[{campaignId}] FormID[{formId}]");
                return null;
            }
        }

        public bool ProcessLead(int campaignId, int formId, string email)
        {
            try
            {
                LogUtils.LogInfo($"ProcessLead CID[{campaignId}] FormID[{formId}] email[{email}] START");

                // get lead file template
                LogUtils.LogInfo($"ProcessLead CID[{campaignId}] FormID[{formId}] email[{email}] ProcessLeadFileTemplate");
                var leadFileTemplate = ProcessLeadFileTemplate(campaignId, formId);

                LogUtils.LogInfo($"ProcessLead CID[{campaignId}] FormID[{formId}] email[{email}] [leadFileTemplate]{JsonConvert.SerializeObject(leadFileTemplate)}");

                // get lead
                LogUtils.LogInfo($"ProcessLead CID[{campaignId}] FormID[{formId}] email[{email}] GetEfoSubmission");
                var lead = GetEfoSubmission(new GetEfoSubmissionRequestModel { CampaignId = campaignId, FormId = formId, Email = email }).GetAwaiter().GetResult();
                LogUtils.LogInfo($"ProcessLead CID[{campaignId}] FormID[{formId}] email[{email}] [lead]{JsonConvert.SerializeObject(lead)}");

                // merge/massage data
                var fields = leadFileTemplate.FieldListString.Split(',');
                var contactData = (lead.ContactJsonResult != null)
                    ? new Dictionary<string, string>(JsonConvert.DeserializeObject<Dictionary<string, string>>(lead.ContactJsonResult), StringComparer.OrdinalIgnoreCase)
                    : new Dictionary<string, string>();
                var submittedData = (lead.SubmissionJsonResult != null)
                    ? new Dictionary<string, string>(JsonConvert.DeserializeObject<Dictionary<string, string>>(lead.SubmissionJsonResult), StringComparer.OrdinalIgnoreCase)
                    : new Dictionary<string, string>();


                var contactDataFields = contactData.SelectMany(d => d.Key).ToHashSet();

                // special case handler for job_level_c and job_level__c
                if (fields.Any(x => string.Compare(x, "job_level__c", true) == 0) && !contactData.ContainsKey("job_level__c") && contactData.ContainsKey("job_level_c"))
                {
                    contactData.Add("job_level__c", contactData["job_level_c"]);
                }
                else if (fields.Any(x => string.Compare(x, "job_level_c", true) == 0) && !contactData.ContainsKey("job_level_c") && contactData.ContainsKey("job_level__c"))
                {
                    contactData.Add("job_level_c", contactData["job_level__c"]);
                }

                var mergedDictionary = new Dictionary<string, string>();
                foreach (var field in fields)
                {
                    var contactFieldValue = contactData.ContainsKey(field) ? contactData[field] : null;
                    var submittedFieldValue = submittedData.ContainsKey(field) ? submittedData[field] : null;
                    mergedDictionary.Add(field, string.IsNullOrWhiteSpace(submittedFieldValue) ? contactFieldValue : submittedFieldValue);

                    if (string.Compare(field, "publisher_created_date__c", true) == 0 && !string.IsNullOrWhiteSpace(mergedDictionary[field]))
                    {
                        DateTime dateResult;
                        if (DateTime.TryParse(mergedDictionary[field], out dateResult))
                        {
                            mergedDictionary[field] = dateResult.ToString("yyyy-MM-dd HH:mm:ss");
                        }
                    }
                }

                lead.MergedDetailsJson = JsonConvert.SerializeObject(mergedDictionary);

                LogUtils.LogInfo($"ProcessLead CID[{campaignId}] FormID[{formId}] email[{email}] [MergedDetailsJson]{lead.MergedDetailsJson}");

                lead.IsProcessed = true;
                lead.DateProcessed = DateTime.Now;

                // update
                var result = UpsertSubmission(_mapper.Map<EFOSubmissionDto>(lead)).GetAwaiter().GetResult();

                LogUtils.LogInfo($"ProcessLead CID[{campaignId}] FormID[{formId}] email[{email}] [result]{result}");

                LogUtils.LogInfo($"ProcessLead CID[{campaignId}] FormID[{formId}] email[{email}] START");

                return true;
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex, $"ProcessLead CID[{campaignId}] FormID[{formId}] email[{email}]");
                return false;
            }
        }
        #endregion

        #region lead export
        public async Task<byte[]> ExportLeads(int campaignId, int formId, DateTime dateFrom, DateTime dateTo)
        {
            //var leadFileTemplate = await GetLeadFileTemplate(new GetLeadFileTemplateRequestModel { CampaignId = campaignId, FormId = formId });
            var leadFileTemplate = ProcessLeadFileTemplate(campaignId, formId);

            var extractedRecords = new List<Dictionary<string, string>>();

            if (leadFileTemplate == null)
            {
                LogUtils.LogERROR(new Exception("ProcessLeadFileTemplate return null"));
                return null;
            }
            if (leadFileTemplate.FieldListString == null)
            {
                LogUtils.LogERROR(new Exception("leadFileTemplate.FieldListString return null"));
                return null;
            }
            var fields = leadFileTemplate.FieldListString.Split(',');

            int pagesize = 100;
            var request = new EfoSubmissionListRequestModel
            {
                CampaignId = campaignId,
                FormId = formId,
                DateFrom = dateFrom,
                DateTo = dateTo,
                IsProcessed = true,
                Pagination = new PaginationModel
                {
                    IncludeTotal = true,
                    Skip = 0,
                    Take = pagesize,
                    LastPaginationToken = ""
                }
            };

            var leads = new List<EFOSubmissionModel>();
            string paginationToken = "";
            int currentPage = 0;

            do
            {
                request.Pagination.Skip = pagesize * currentPage;
                request.Pagination.LastPaginationToken = paginationToken;

                var result = await GetSubmissions(request);

                var itemCount = result.Items.Count();
                leads.AddRange(result.Items);

                paginationToken = result.LastPaginationToken;

                if (itemCount < pagesize) break;

                currentPage++;
            }
            while (!string.Equals(paginationToken, "{}", StringComparison.Ordinal));

            foreach (var lead in leads)
            {
                if (!string.IsNullOrWhiteSpace(lead.MergedDetailsJson))
                {

                    var row = new List<string>();
                    var leadData = new Dictionary<string, string>(JsonConvert.DeserializeObject<Dictionary<string, string>>(lead.MergedDetailsJson), StringComparer.OrdinalIgnoreCase);

                    foreach (var key in leadData.Keys.ToList())
                    {
                        if (key.Contains("cq_response") && leadData[key] != null)
                        {
                            Console.WriteLine($"{leadData[key]}");
                            leadData[key] = leadData[key].Replace("_", " ");
                            Console.WriteLine($"Convert to: {leadData[key]}");
                        }
                    }

                    extractedRecords.Add(leadData);
                }
            }

            var exportedLeads = this.CreateExcelBytes(extractedRecords);

            return exportedLeads;
        }

        public byte[] CreateExcelBytes(List<Dictionary<string, string>> records)
        {
            var headers = records.SelectMany(d => d.Keys).Distinct().ToList();

            using (var memoryStream = new MemoryStream())
            {
                using (SpreadsheetDocument document = SpreadsheetDocument.Create(memoryStream, SpreadsheetDocumentType.Workbook, true))
                {
                    WorkbookPart workbookPart = document.AddWorkbookPart();
                    workbookPart.Workbook = new Workbook();

                    WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                    SheetData sheetData = new SheetData();

                    // Header row
                    Row headerRow = new Row();
                    foreach (var header in headers)
                    {
                        headerRow.AppendChild(new Cell
                        {
                            DataType = CellValues.String,
                            CellValue = new CellValue(header)
                        });
                    }
                    sheetData.AppendChild(headerRow);

                    // Data rows
                    foreach (var record in records)
                    {
                        Row row = new Row();
                        foreach (var header in headers)
                        {
                            record.TryGetValue(header, out string value);
                            row.AppendChild(new Cell
                            {
                                DataType = CellValues.String,
                                CellValue = new CellValue(value ?? "")
                            });
                        }
                        sheetData.AppendChild(row);
                    }

                    worksheetPart.Worksheet = new Worksheet(sheetData);
                    workbookPart.Workbook.AppendChild(new Sheets());
                    workbookPart.Workbook.GetFirstChild<Sheets>().AppendChild(new Sheet()
                    {
                        Id = workbookPart.GetIdOfPart(worksheetPart),
                        SheetId = 1,
                        Name = "Sheet1"
                    });

                    workbookPart.Workbook.Save();
                }

                //File.WriteAllBytes("C:\\Users\\Ryan.Juanir\\Desktop\\test\\sample4.csv", memoryStream.ToArray());

                return memoryStream.ToArray();
            }
        }

        private static Cell CreateCell(string text)
        {
            return new Cell()
            {
                DataType = CellValues.String,
                CellValue = new CellValue(text)
            };
        }

        #endregion

        #region EventBridgeRule

        public BoolResponseModel UpdateEventBridgeRule(EventBridgeScheduleRequestModel request)
        {
            var response = new BoolResponseModel();

            var awsRegion = RegionEndpoint.GetBySystemName(_efoSettings.AWSRegion);

            AmazonEventBridgeClient eventBridgeClient;

#if DEBUGX
            // 
#else
            if (!string.IsNullOrWhiteSpace(_efoSettings.AccessKey) && !string.IsNullOrWhiteSpace(_efoSettings.SecretKey))
            {

                eventBridgeClient = new AmazonEventBridgeClient(_efoSettings.AccessKey, _efoSettings.SecretKey, _efoSettings.SessionToken, awsRegion);
            }
            else
            {
                eventBridgeClient = new AmazonEventBridgeClient(awsRegion);
            }
#endif

            var listRulesRequest = new ListRulesRequest()
            {
                NamePrefix = request.RuleName,
                EventBusName = request.EventBusName
            };

            var eventBridgeRules = eventBridgeClient.ListRulesAsync(listRulesRequest).GetAwaiter().GetResult();

            if (eventBridgeRules != null)
            {
                var rule = eventBridgeRules.Rules.FirstOrDefault();

                var putRuleRequest = new PutRuleRequest()
                {
                    Name = rule.Name,
                    State = request.State ? RuleState.ENABLED : RuleState.DISABLED,
                    ScheduleExpression = request.CronExpression,
                    EventBusName = rule.EventBusName,
                    RoleArn = rule.RoleArn,
                    Description = rule.Description,
                    EventPattern = rule.EventPattern
                };


                var updateScheduler = eventBridgeClient.PutRuleAsync(putRuleRequest).GetAwaiter().GetResult();

                if (updateScheduler == null && updateScheduler.HttpStatusCode != System.Net.HttpStatusCode.OK)
                {
                    response.Data.Success = false;
                }
            }
            else
            {
                response.Data.Success = false;
            }

            return response;
        }

        #endregion

        public async Task<PaginatedResultModel<EFOSubmissionModel>> GetEfoRecords(EfoRecordsListRequestModel request)
        {
            try
            {
                return _mapper.Map<PaginatedResultModel<EFOSubmissionModel>>(await _efoSubmissionRepository.GetEfoRecords(request));
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task<BaseChangeTrackedResponseModel<EFOSubmissionDto>> UpdateEfoConvertrUpload(UpdateEfoConvertrUpload dto)
        {
            try
            {
                var response = await _efoSubmissionRepository.UpdateEfoConvertrUpload(dto);

                return response;
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public List<int> GetFormIds(int cid)
        {
            var authModelLite = GetCurrentSecretAccessToken();

            if (authModelLite != null)
                _convertrGateway.GenerateAuthHeaders(authModelLite.ExpiresIn, authModelLite.AccessToken);
            else
                _convertrGateway.GenerateAuthHeaders();

            var forms = _convertrGateway.GetFormByCid(cid);

            if (forms == null)
                return new List<int>();

            return forms.Select(form => form.Id).ToList();
        }

        public async Task<PaginatedResultModel<EFOSubmissionModel>> GetRecordsByCampaignAndForm(EfoRecordsByCampaignAndFormIdRequestModel request)
        {
            try
            {
                return _mapper.Map<PaginatedResultModel<EFOSubmissionModel>>(await _efoSubmissionRepository.GetRecordsByCampaignAndForm(request));
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task<PaginatedResultModel<EFOSubmissionModel>> updateCampaignForms(UpdateRecordsByCampaignAndFormIdRequestModel request)
        {
            try
            {

                var response = new PaginatedResultModel<EFOSubmissionModel>();
                var items = new List<EFOSubmissionModel>();

                var payload = new EfoRecordsByCampaignAndFormIdRequestModel()
                {
                    CampaignId = request.CampaignId,
                    FormId = request.FormId,
                    Pagination = new PaginationModel()
                    {
                        Take = request.Pagination.Take,
                        Skip = request.Pagination.Skip,
                        IncludeTotal = true
                    }
                };

                var result = await _efoSubmissionRepository.GetRecordsByCampaignAndForm(payload);

                if (result.Items.Any())
                {
                    foreach (var item in result.Items)
                    {
                        item.FormId = request.UploadedFormId;
                        var record = await _efoSubmissionRepository.UpsertSubmission(item);

                        items.Add(_mapper.Map<EFOSubmissionModel>(record.Data));
                    }
                }

                if (items.Any())
                {
                    response.Items = items;
                    response.TotalCount = result.TotalCount;
                }

                return response;
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public BoolResponseModel UpdateVisibilityTimeout(SQSVisibilityTimeoutRequestModel request)
        {
            try
            {

                var response = new BoolResponseModel();
                var messages = new List<string>();

                // Receive messages.
                var rcvRequest = new ReceiveMessageRequest
                {
                    MessageAttributeNames = new List<string>() { "All" },
                    QueueUrl = request.QueueUrl
                };
                var rcvResponse = _client.ReceiveMessageAsync(rcvRequest).GetAwaiter().GetResult();

                // Change visibility timeout for each message.
                if (rcvResponse.Messages.Any())
                {
                    foreach (var message in rcvResponse.Messages)
                    {
                        var visRequest = new ChangeMessageVisibilityRequest
                        {
                            QueueUrl = request.QueueUrl,
                            ReceiptHandle = message.ReceiptHandle,
                            VisibilityTimeout = request.VisibilityTimeoutInSeconds
                        };

                        var result = _client.ChangeMessageVisibilityAsync(visRequest).GetAwaiter().GetResult();

                        if (result != null && result.HttpStatusCode == System.Net.HttpStatusCode.OK)
                        {
                            response.Data.Success = true;
                        }
                    }
                }
                else
                {
                    messages.Add("No messages to change visibility for.");

                }

                if (messages.Any())
                {
                    response.Errors = messages;
                    response.Data.Success = false;
                }

                return response;
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public BoolResponseModel PurgeQueue(SQSPurgeQueueRequestModel request)
        {
            try
            {

                var response = new BoolResponseModel();
                var messages = new List<string>();

                var purged = _client.PurgeQueueAsync(request.QueueUrl).GetAwaiter().GetResult();

                if (purged.HttpStatusCode == System.Net.HttpStatusCode.OK)
                {
                    response.Data.Success = true;
                }
                else
                {
                    messages.Add($"Failed to purged queue: {request.QueueUrl}");
                }

                if (messages.Any())
                {
                    response.Errors = messages;
                    response.Data.Success = false;
                }

                return response;
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task PublishEfoEntry(EntryResultModel entry)
        {
            try
            {
                var serialized = JsonConvert.SerializeObject(entry);

                var req = new SendMessageRequest();
                req.QueueUrl = _siteListSettings.Sites.Where(x => x.WorkspaceId == entry.WorkspaceId).FirstOrDefault().SaveLeadQueueUrl;
                req.MessageBody = serialized;

                LogUtils.LogInfo($"Publishing: {serialized}");

                await _sqsPublisher.PublishMessage(req);

                LogUtils.LogInfo($"Successfully published SaveLead Queue entry.");
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public WPSettingResponseModel CreateNewWPSetting(WPSettingModel request)
        {
            var response = new WPSettingResponseModel();

            var errors = new List<string>();

            var dtoMap = _mapper.Map<WPSettingDto>(request);

            if (dtoMap != null)
            {
                dtoMap.IsDeleted = false;
                dtoMap.STEnabled = dtoMap.STEnabled.HasValue ? dtoMap.STEnabled.Value : false;
                dtoMap.EGEnabled = dtoMap.EGEnabled.HasValue ? dtoMap.EGEnabled.Value : false;
                dtoMap.TTIEnabled = dtoMap.TTIEnabled.HasValue ? dtoMap.TTIEnabled.Value : false;
                dtoMap.IsConvertrEnabled = dtoMap.IsConvertrEnabled.HasValue ? dtoMap.IsConvertrEnabled.Value : false;
                dtoMap.IsReprocessedEnabled = dtoMap.IsReprocessedEnabled.HasValue ? dtoMap.IsReprocessedEnabled : false;
                dtoMap.ReprocessedFetchSize = dtoMap.ReprocessedFetchSize.HasValue ? dtoMap.ReprocessedFetchSize : 25;
                dtoMap.ReprocessedMaxSize = dtoMap.ReprocessedMaxSize.HasValue ? dtoMap.ReprocessedMaxSize : 100;
                dtoMap.ApproximateReceiveCount = dtoMap.ApproximateReceiveCount.HasValue ? dtoMap.ApproximateReceiveCount : 10;

                var wpSetting = _adestraRepository.CreateNewWPSettings(dtoMap);

                if (wpSetting != null)
                {
                    response.Data.Items = _mapper.Map<WPSettingModel>(wpSetting);
                }
                else
                {
                    errors.Add("Failed to Create new WP Setting");
                }
            }
            else
            {
                errors.Add("Bad Request");
            }

            if (errors.Any())
            {
                response.Data.Success = false;
                response.Errors = errors;

            }

            return response;

        }

        public WPSettingResponseModel GetLatestWpSettings()
        {
            var response = new WPSettingResponseModel();

            var errors = new List<string>();

            var wpSetting = _adestraRepository.GetLatestWPSetting();

            if (wpSetting != null)
            {
                response.Data.Items = _mapper.Map<WPSettingModel>(wpSetting);
            }
            else
            {
                errors.Add("Failed to get latest WP Setting");
            }

            if (errors.Any())
            {
                response.Data.Success = false;
                response.Errors = errors;

            }

            return response;

        }

        public List<string> ReadQueueMessages(SQSReadQueueMessageRequestModel request)
        {
            try
            {
                var response = new List<string>();

                var receiveMessageRequest = new ReceiveMessageRequest
                {
                    QueueUrl = request.QueueUrl,
                    MaxNumberOfMessages = request.MaxNumberOfMessages, // Adjust the number of messages to retrieve
                    WaitTimeSeconds = request.WaitTimeSeconds // Long polling
                };

                var queueMessages = _client.ReceiveMessageAsync(request.QueueUrl).GetAwaiter().GetResult();

                if (queueMessages.HttpStatusCode == System.Net.HttpStatusCode.OK)
                {
                    if (queueMessages.Messages.Any())
                    {
                        foreach (var message in queueMessages.Messages)
                        {
                            response.Add(message.Body);
                        }
                    }
                }

                return response;
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public async Task PublishWPSubmissionDLQ(EntryResultModel entry)
        {
            try
            {
                var serialized = JsonConvert.SerializeObject(entry);

                var req = new SendMessageRequest();
                req.QueueUrl = _efoSettings.WPDLQueueUrl;
                req.MessageBody = serialized;

                LogUtils.LogInfo($"Publishing: {serialized}");
                await _sqsPublisher.PublishMessage(req);

                LogUtils.LogInfo($"Successfully published Adestra DLQ entry.");
            }
            catch (Exception ex)
            {
                LogUtils.LogERROR(ex);
                throw;
            }
        }

        public string GetWhitepaperTitle(int campaignId, int whitepaperId, int siteId)
        {
            var whitepapers = _adestraRepository.SearchWhitepaper(campaignId, whitepaperId, siteId);

            if (whitepapers != null)
            {
                LogUtils.LogInfo($"Whitepaper search result: [{JsonConvert.SerializeObject(whitepapers)}] for CampaignId:[{campaignId}] WhitepaperId:[{whitepaperId}] SiteId:[{siteId}].");
                return whitepapers.FirstOrDefault()?.Title;
            }
            else
            {
                LogUtils.LogInfo($"Unableto find whitepaper for CampaignId:[{campaignId}] WhitepaperId:[{whitepaperId}] SiteId:[{siteId}].");
            }

            return string.Empty;
        }

        public BoolResponseModel AddLeadDownloadedDetail(LeadDownloadedRequestModel request)
        {
            var response = new BoolResponseModel();

            var errorList = new List<string>();

            if (!string.IsNullOrWhiteSpace(request.Url))
            {

                var queryParams = HttpUtility.UrlDecode(request.Url);

                if (!string.IsNullOrWhiteSpace(queryParams))
                {
                    var dtoMap = new LeadDownloadDetailsDto();

                    if (queryParams.Contains("domain"))
                    {
                        dtoMap.SiteName = HttpUtility.ParseQueryString(queryParams).Get("domain");

                        if (dtoMap.SiteName.ToLower().Contains("st"))
                        {
                            dtoMap.SiteId = 1;
                        }
                        else if (dtoMap.SiteName.ToLower().Contains("eg"))
                        {
                            dtoMap.SiteId = 2;
                        }
                        else
                        {
                            dtoMap.SiteId = 3;
                        }
                    }
                    else
                    {
                        Console.WriteLine($"No CampaignId in the url");
                    }

                    if (queryParams.ToLower().Contains("utm_id"))
                    {
                        dtoMap.CampaignId = Int32.Parse(HttpUtility.ParseQueryString(queryParams).Get("utm_id"));
                    }
                    else
                    {
                        Console.WriteLine($"No CampaignId in the url");
                    }

                    if (request.Url.ToLower().Contains("form-id"))
                    {
                        dtoMap.FormId = Int32.Parse(HttpUtility.ParseQueryString(queryParams).Get("form-id"));
                    }
                    else
                    {
                        Console.WriteLine($"No FormId in the url");
                    }

                    if (request.Url.ToLower().Contains("email"))
                    {
                        dtoMap.Email = HttpUtility.ParseQueryString(queryParams).Get("email");
                    }
                    else
                    {
                        Console.WriteLine($"No Email in the url");
                    }

                    // Get AssetDownloaded  (whitepaper title) from Jerome's module
                    if (request.Url.Contains("ddg"))
                    {
                        var ddgId = HttpUtility.ParseQueryString(new Uri(queryParams).Query).Get("ddg");
                        LogUtils.LogInfo($"ddg: {ddgId}");

                        if (!string.IsNullOrEmpty(ddgId))
                        {
                            var formData = _contentHubGateway.GetForm(ddgId);

                            if (formData?.Data != null)
                            {
                                LogUtils.LogInfo($"FormData: [{JsonConvert.SerializeObject(formData.Data)}]");

                                dtoMap.AssetDownloaded = this.GetWhitepaperTitle(formData.Data.CampaignId, formData.Data.WhitePaperId, formData.Data.SiteId);

                                LogUtils.LogInfo($"AssetDownloaded: {dtoMap.AssetDownloaded}");
                            }
                            else
                            {
                                LogUtils.LogERROR($"Unable to retrieve FormId [{ddgId}]");
                            }
                        }
                        else
                        {
                            LogUtils.LogERROR($"Url 'ddg' field is empty");
                        }
                    }
                    else
                    {
                        LogUtils.LogERROR($"Url does not contain 'ddg' information");
                    }

                    dtoMap.IPAddress = request.IPAddress;
                    dtoMap.DateDownloaded = DateTime.UtcNow;
                    dtoMap.Url = request.Url;

                    var addDetail = _leadDownloadedDetailRepository.AddLeadDownloaded(dtoMap);

                    if (addDetail != null)
                    {
                        response.Data.Success = true;
                    }
                    else
                    {
                        errorList.Add($"Error adding lead downloaded details");
                    }
                }
                else
                {
                    errorList.Add("Cant decode url");
                }
            }
            else
            {
                errorList.Add($"Badrequest null request model.");
            }

            if (errorList.Any())
            {
                response.Errors = errorList;
                response.Data.Success = false;
            }

            return response;
        }

        public BoolResponseModel PublishUploadedConvertrFile(GenerateUploadedConvertrFileModel request)
        {
            var response = new BoolResponseModel();
            var errorList = new List<string>();

            if (request != null)
            {
                var payload = JsonConvert.SerializeObject(request);
                PublishSQSMessage(_leadFileSettings.UploadedConvertFileQueue, payload, "Uploaded Convertr File Via API");
            }
            else
            {
                errorList.Add("Bad request");
            }

            if (errorList.Any())
            {
                response.Data.Success = false;
                response.Errors = errorList;
            }

            return response;
        }

        public BoolResponseModel PublishConvertrLeadUpload(ConvertrLeadUploadModel request)
        {
            var response = new BoolResponseModel();
            var errorList = new List<string>();

            if (request != null)
            {
                var payload = JsonConvert.SerializeObject(request);
                PublishSQSMessage(_efoSettings.ConvertrLeadUploadQueue, payload, "Convertr Lead Upload Via API");
            }
            else
            {
                errorList.Add("Bad request");
            }

            if (errorList.Any())
            {
                response.Data.Success = false;
                response.Errors = errorList;
            }

            return response;

        }

        public BoolResponseModel PublishConvertrPublisher(PublisherModel request)
        {
            var response = new BoolResponseModel();
            var errorList = new List<string>();

            if (request != null)
            {
                var payload = JsonConvert.SerializeObject(request);
                PublishSQSMessage(_efoSettings.ConvertrPublisherQueue, payload, "Convertr Publisher Via API");
            }
            else
            {
                errorList.Add("Bad request");
            }

            if (errorList.Any())
            {
                response.Data.Success = false;
                response.Errors = errorList;
            }

            return response;

        }

        public BoolResponseModel AutoUploadMockData(AutoUploadMockDataRequestModel request)
        {
            var response = new BoolResponseModel();
            var errorList = new List<string>();

            if (request.CampaignId > 0 && request.FormId > 0 && request.File != null)
            {
                var fileBytes = FileHelper.FileMemoryStreamConverter(request.File);

                using (MemoryStream stream = new MemoryStream(fileBytes))
                using (SpreadsheetDocument document = SpreadsheetDocument.Open(stream, false))
                {
                    WorkbookPart workbookPart = document.WorkbookPart;
                    Sheet sheet = workbookPart.Workbook.Sheets.Elements<Sheet>().First();
                    WorksheetPart worksheetPart = (WorksheetPart)workbookPart.GetPartById(sheet.Id);
                    SheetData sheetData = worksheetPart.Worksheet.Elements<SheetData>().First();
                    SharedStringTablePart sharedStringPart = workbookPart.SharedStringTablePart;

                    var rows = sheetData.Elements<Row>().ToList();
                    var headers = rows[0].Elements<Cell>().Select(cell => FileHelper.GetCellValue(cell, sharedStringPart)).ToList();

                    var jsonList = new List<Dictionary<string, string>>();

                    foreach (var row in rows.Skip(1))
                    {
                        var rowData = new Dictionary<string, string>();
                        var cells = row.Elements<Cell>().ToList();

                        for (int i = 0; i < headers.Count; i++)
                        {
                            string header = headers[i];
                            string value = i < cells.Count ? FileHelper.GetCellValue(cells[i], sharedStringPart) : "";
                            rowData[header] = value;
                        }

                        // Insert record to Dynamodb
                        var dtoMap = new EFOSubmissionDto()
                        {
                            CampaignId = request.CampaignId,
                            FormId = request.FormId,
                            Email = rowData.Where(w => w.Key == "email").Select(s => s.Value).FirstOrDefault(),
                            IsUploadedToConvertr = false,
                            IsProcessed = true,
                            PublisherCreatedDate = DateTime.Now,
                            DateProcessed = DateTime.Now,
                            IsNotInContactDB = false,
                            MergedDetailsJson = JsonConvert.SerializeObject(rowData, Formatting.Indented)
                        };

                        var upsert = _efoSubmissionRepository.UpsertSubmission(dtoMap).GetAwaiter().GetResult();
                        
                        if (upsert.Data == null && upsert.HasErrors)
                        {
                            errorList.Add($"Cant insert this record contains email: {rowData.Where(w => w.Key == "email").Select(s => s.Value).ToString()}");
                        }
                        else
                        {
                            Console.WriteLine($"Successfully inserted mock data with campaignId: {request.CampaignId} formId: {request.FormId} email: {upsert.Data.Email}");
                        }

                        jsonList.Add(rowData);

                    }

                    string jsonOutput = JsonConvert.SerializeObject(jsonList, Formatting.Indented);

                    Console.WriteLine(jsonOutput);
                }

            }
            else
            {
                errorList.Add($"Bad request check campaignId/formid and file uploaded");
            }

            if (errorList.Any())
            {
                response.Data.Success = false;
                response.Errors = errorList;
            }

            return response;

        }

    }
}
