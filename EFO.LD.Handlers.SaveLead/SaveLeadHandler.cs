using System.Diagnostics;
using System.Text.Json.Nodes;
using System.Text.Json;
using System.Web;
using Amazon;
using Amazon.Lambda.Core;
using Amazon.SQS;
using Amazon.SQS.Model;
using AutoMapper;
using EFO.LD.Core.Constants;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Contact;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Gateways.ContentHub;
using EFO.LD.Lambda.Base;
using Newtonsoft.Json;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Handlers.SaveLead
{
    public interface ISaveLeadHandler : IHandler
    {
        Task Handle(SQSMessage record, ILambdaContext context, Func<string, string> resetAlarm);
    }

    public class SaveLeadHandler : ISaveLeadHandler
    {
        private readonly IMapper _mapper;
        private readonly AmazonSQSClient _client;
        private readonly EfoSettings _efoSettings;
        private readonly ICmsSiteListSettings _siteListSettings;
        private readonly IEfoService _efoService;
        private readonly ICampaignService _campaignService;
        private readonly IContentHubGateway _contentHubGateway;
        private CmsSettings _site = new CmsSettings();

        public SaveLeadHandler(
            IMapper mapper,
            EfoSettings efoSettings,
            ICmsSiteListSettings siteListSettings,
            IEfoService efoService,
            ICampaignService campaignService,
            IContentHubGateway contentHubGateway
            )
        {
            _mapper = mapper;
            _efoSettings = efoSettings;
            _siteListSettings = siteListSettings;
            _efoService = efoService;
            _campaignService = campaignService;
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

        public Task Handle(SQSMessage record, ILambdaContext context, Func<string, string> resetAlarm)
        {
            Stopwatch stopWatch = new Stopwatch();
            stopWatch.Start();

            Dictionary<string, string> metaData = new Dictionary<string, string>();
            string eventInfo = string.Empty;

            Console.WriteLine($"Save Lead Handler started. MesssageId: {record.MessageId}");

            try
            {
                var message = JsonConvert.DeserializeObject<EntryResultModel>(record.Body);

                _site = _siteListSettings.Sites.FirstOrDefault(s => s.WorkspaceId == message.WorkspaceId);

                eventInfo = $"MesssageId: {record.MessageId} WorkspaceId: [{message.WorkspaceId}] CampaignId: [{message.CampaignId}] FormId: [{message.FormId}] Email: [{message.Email}]";
                metaData = new Dictionary<string, string> {
                    { "WorkspaceId", message.WorkspaceId.ToString()},
                    { "CampaignId", message.CampaignId.ToString()},
                    { "FormId", message.FormId.ToString()},
                    { "Email", message.Email}
                };

                if (!message.FormId.HasValue || message.FormId.Value == 0)
                {
                    Console.WriteLine($"Error. Invalid message. FormId: {(message.FormId.HasValue ? message.FormId.Value : 0)}");
                    DeleteMessage(record.ReceiptHandle);
                    return Task.CompletedTask;
                }

                if (message == null)
                {
                    var sqsMessage = JsonConvert.SerializeObject(record);
                    Console.WriteLine($"Error. Invalid message.  {sqsMessage}");
                    DeleteMessage(record.ReceiptHandle);
                    return Task.CompletedTask;
                }

                Console.WriteLine($"Processing {eventInfo}");

                MetricUtils.TrackDuration(
                    MetricConstants.SaveLead.SAVE_LEAD_DURATION,
                    async () =>
                    {
                        // add asset download if it doesn't exist
                        if (string.IsNullOrEmpty(message.AssetDownloaded))
                        {
                            LogUtils.LogInfo($"AssetDownloaded field is empty {eventInfo}");

                            // TODO: Get AssetDownloaded  (whitepaper title) from Jerome's module
                            if (message.LinkUrl.Contains("ddg"))
                            {
                                var ddgId = HttpUtility.ParseQueryString(new Uri(message.LinkUrl).Query).Get("ddg");
                                LogUtils.LogInfo($"ddg: {ddgId} {eventInfo}");

                                if (!string.IsNullOrEmpty(ddgId))
                                {
                                    var formData = _contentHubGateway.GetForm(ddgId);

                                    if (formData?.Data != null)
                                    {
                                        LogUtils.LogInfo($"FormData: [{JsonConvert.SerializeObject(formData.Data)}] {eventInfo}");

                                        // overwrite jsonresult with the dynamic custom questions

                                        message.JsonResult = string.Empty;
                                        message.AssetDownloaded = _efoService.GetWhitepaperTitle(formData.Data.CampaignId, formData.Data.WhitePaperId, formData.Data.SiteId);

                                        var json = JsonConvert.SerializeObject(message);

                                        JsonNode root = JsonNode.Parse(json);

                                        if (root is JsonObject obj && obj["CustomQuestionReponses"] is JsonObject customResponses)
                                        {
                                            foreach (var kvp in customResponses)
                                            {
                                                obj[kvp.Key] = kvp.Value?.DeepClone();
                                            }

                                            obj.Remove("CustomQuestionReponses");
                                        }

                                        string updatedJson = root.ToJsonString(new JsonSerializerOptions { WriteIndented = true });

                                        message.JsonResult = updatedJson.Trim();

                                        LogUtils.LogInfo($"AssetDownloaded: {message.AssetDownloaded} {eventInfo}");
                                    }
                                    else
                                    {
                                        LogUtils.LogERROR($"Unable to retrieve FormId [{ddgId}] {eventInfo}");
                                    }
                                }
                                else
                                {
                                    LogUtils.LogERROR($"LinkUrl 'ddg' field is empty {eventInfo}");
                                }
                            }
                            else
                            {
                                LogUtils.LogERROR($"LinkUrl does not contain 'ddg' information {eventInfo}");
                            }
                        }

                        ProcessSubmission(message);

                        MetricUtils.RecordCounter(MetricConstants.SaveLead.SAVE_LEAD_PROCESSED, metaData);
                    });
            }
            catch (Exception ex)
            {
                MetricUtils.RecordCounter(MetricConstants.SaveLead.SAVE_LEAD_ERROR, metaData);

                var errrorMessage = (ex is RestServerSideException) ? $"{((RestServerSideException)ex).Content}. status[{((RestServerSideException)ex).HttpCode}]. {ex.Message}" : ex.Message;
                Console.WriteLine($"Error executing record[{JsonConvert.SerializeObject(record)}]. Exception: {errrorMessage}, StackTrace: {ex.StackTrace}]");

                // Send to DLQ
                _efoService.PublishSQSMessage(_site.SaveLeadDLQQueueUrl, record.Body, "SaveLead DLQ");
            }
            finally
            {
                Console.WriteLine($"Deleting message with {eventInfo}");
                DeleteMessage(record.ReceiptHandle);
                Console.WriteLine($"Deleted message with {eventInfo}");

                stopWatch.Stop();

                double durationInSecods = stopWatch.Elapsed.TotalSeconds;

                LogUtils.LogInfo($"Save Lead Handler finished. {eventInfo} ElapsedInSeconds: [{durationInSecods}].");
            }

            return Task.CompletedTask;
        }

        private void ProcessSubmission(EntryResultModel message)
        {
            var submissionDto = new EFOSubmissionDto();

            var request = new GetEfoSubmissionRequestModel()
            {
                CampaignId = message.CampaignId,
                Email = message.Email,
                FormId = message.FormId ?? 0,
            };

            var submissionData = _efoService.GetEfoSubmission(request).GetAwaiter().GetResult();

            if (submissionData == null || (submissionData != null && !(submissionData.IsNotInContactDB ?? false)))
            {
                if (submissionData == null)
                {
                    submissionDto = new EFOSubmissionDto()
                    {
                        CampaignId = message.CampaignId,
                        Email = message.Email,
                        SubmissionJsonResult = message.JsonResult.ToString().Trim(),
                        FormId = message.FormId ?? 0,
                        PublisherCreatedDate = message.PublisherCreatedDate,
                        UpdatedBy = 1,
                        CreatedBy = 1,
                        IsNotInContactDB = false,
                        IsProcessed = false
                    };
                }
                else
                {
                    submissionDto = _mapper.Map<EFOSubmissionDto>(submissionData);
                    submissionDto.SubmissionJsonResult = message.JsonResult.ToString().Trim();
                    submissionDto.PublisherCreatedDate = message.PublisherCreatedDate;
                    submissionDto.FormId = message.FormId ?? 0;
                    submissionDto.CampaignId = message.CampaignId;
                    submissionDto.Email = message.Email;
                    submissionDto.IsNotInContactDB = false;
                }

                var submissionDataPayload = JsonConvert.SerializeObject(submissionDto);

                Console.WriteLine($"Entry Payload: {submissionDataPayload}");

                var submission = _efoService.UpsertSubmission(submissionDto).GetAwaiter().GetResult();

                if (!submission.HasErrors && submission.Data != null)
                {
                    Console.WriteLine($"Successfully Inserted EFO Submission Entry. CampaignId: {submission.Data.CampaignId} Email: {submission.Data.Email} FormId: {submission.Data.FormId}");

                    var contactPayload = new EFO.LD.Core.Models.Contact.ContactRequestModel
                    {
                        Email = submission.Data.Email,
                        CampaignId = submission.Data.CampaignId
                    };

                    var tableExist = _campaignService.TableExists(contactPayload.CampaignId.ToString());

                    if (tableExist.Data.Success)
                    {
                        Console.WriteLine($"Table exist. cid_{submission.Data.CampaignId}");

                        var contact = _campaignService.GetContactByCIDAndEmail(contactPayload.CampaignId.ToString(), contactPayload.Email);

                        if (contact != null && contact.Contact != null)
                        {
                            var contactData = JsonConvert.DeserializeObject<ContactModel>(contact.Contact);

                            submission.Data.ContactJsonResult = contact.Contact;
                            submission.Data.FirstName = contactData.FirstName;
                            submission.Data.LastName = contactData.LastName;
                            submission.Data.Address = contactData.Address;
                            submission.Data.City = contactData.City;
                            submission.Data.Country = contactData.Country;
                            submission.Data.PostCode = contactData.PostCode;
                            submission.Data.Telephone = contactData.Telephone;
                            submission.Data.CompanyName = contactData.CompanyName;
                            submission.Data.CompanySize = contactData.CompanySize;
                            submission.Data.CompanyRevenue = contactData.CompanyRevenue;
                            submission.Data.Industry = contactData.Industry;
                            submission.Data.JobTitle = contactData.JobTitle;
                            submission.Data.JobLevel = contactData.JobLevel;
                            submission.Data.LinkedInUrl = contactData.LinkedInUrl;
                            submission.Data.IsNotInContactDB = false;
                            submission.Data.IsProcessed = false;

                            // Update data of this submission entry

                            var contactDataPayload = JsonConvert.SerializeObject(submission.Data);

                            Console.WriteLine($"Contact Payload: {contactDataPayload}");

                            var updateSubmission = _efoService.UpsertSubmission(submission.Data).GetAwaiter().GetResult();

                            if (updateSubmission.HasErrors)
                            {
                                Console.WriteLine($"Error in updating using contact api. CampaignId: {submissionDto.CampaignId} Email: {submissionDto.Email} FormId: {submission.Data.FormId}");
                            }
                            else
                            {
                                Console.WriteLine($"Successfully Updated EFO Submission Entry. CampaignId: {submission.Data.CampaignId} Email: {submission.Data.Email} FormId: {submission.Data.FormId}");

                                // Publish to SQS
                                var payload = new EFOSubmissionEntryModel()
                                {
                                    WorkspaceId = message.WorkspaceId,
                                    CampaignId = updateSubmission.Data.CampaignId,
                                    FormId = updateSubmission.Data.FormId,
                                    Email = updateSubmission.Data.Email
                                };

                                _efoService.PublishSQSMessage(_site.ProcessLeadQueueUrl, JsonConvert.SerializeObject(payload), "EFO submission entry");

                                Console.WriteLine($"Successfully published efo submission entry CampaignId : {updateSubmission.Data.CampaignId} Email: {updateSubmission.Data.Email} FormId: {submission.Data.FormId}.");
                            }
                        }
                        else
                        {
                            Console.WriteLine($"No Contact API Result. CampaignId: {submission.Data.CampaignId} Email: {submission.Data.Email} FormId: {submission.Data.FormId}");

                            submission.Data.IsNotInContactDB = true;
                            submission.Data.IsProcessed = false;
                            submission.Data.DateProcessed = null;
                            submission.Data.ContactJsonResult = null;
                            submission.Data.MergedDetailsJson = null;

                            var updateSubmission = _efoService.UpsertSubmission(submission.Data).GetAwaiter().GetResult();

                            if (updateSubmission.HasErrors)
                            {
                                Console.WriteLine($"Error in updating using contact api. CampaignId: {submissionDto.CampaignId} Email: {submissionDto.Email} FormId: {submission.Data.FormId}");
                            }
                            else
                            {
                                Console.WriteLine($"Successfully Updated EFO Submission Entry. CampaignId: {submission.Data.CampaignId} Email: {submission.Data.Email} FormId: {submission.Data.FormId}");
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Table dont exist. cid_{submission.Data.CampaignId}");

                        Console.WriteLine($"No Contact API Result. CampaignId: {submission.Data.CampaignId} Email: {submission.Data.Email} FormId: {submission.Data.FormId}");

                        submission.Data.IsNotInContactDB = true;

                        var updateSubmission = _efoService.UpsertSubmission(submission.Data).GetAwaiter().GetResult();

                        if (updateSubmission.HasErrors)
                        {
                            Console.WriteLine($"Error in updating using contact api. CampaignId: {submissionDto.CampaignId} Email: {submissionDto.Email} FormId: {submission.Data.FormId}");
                        }
                        else
                        {
                            Console.WriteLine($"Successfully Updated EFO Submission Entry. CampaignId: {submission.Data.CampaignId} Email: {submission.Data.Email} FormId: {submission.Data.FormId}");
                        }
                    }
                }
                else
                {
                    Console.WriteLine($"Error in updating dynamodb using Wordpress api. CampaignId: {submissionDto.CampaignId} Email: {submissionDto.Email} FormId: {submission.Data.FormId}");
                }
            }
            else
            {
                if (submissionData.IsProcessed)
                {
                    Console.WriteLine($"Entry reprocess. CampaignId: {message.CampaignId} Email: {message.Email} FormId: {message.FormId}");
                }
                if (submissionData.IsNotInContactDB ?? false)
                {
                    Console.WriteLine($"Entry skipped, it is flagged as No Contact API Result. CampaignId: {message.CampaignId} Email: {message.Email} FormId: {message.FormId}");
                }
                else
                {
                    Console.WriteLine($"Entry skipped. CampaignId: {message.CampaignId} Email: {message.Email} FormId: {message.FormId}");
                }
            }

            Console.WriteLine($"Campaign entry is processed. CampaignId: {message.CampaignId} Email: {message.Email} FormId: {message.FormId}");
        }

        private void DeleteMessage(string receiptHandle)
        {
            _client.DeleteMessageAsync(new DeleteMessageRequest
            {
                QueueUrl = _site.SaveLeadQueueUrl,
                ReceiptHandle = receiptHandle
            });

            Console.WriteLine($"Successfully deleted message. ReceiptID: {receiptHandle} from {_site.SaveLeadQueueUrl}");
        }
    }
}
