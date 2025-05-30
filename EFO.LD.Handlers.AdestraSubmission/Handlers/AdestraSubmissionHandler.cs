using Amazon;
using Amazon.DynamoDBv2;
using Amazon.EventBridge.Model.Internal.MarshallTransformations;
using Amazon.Lambda.Core;
using Amazon.Lambda.SQSEvents;
using Amazon.Runtime.Internal.Util;
using Amazon.SQS;
using Amazon.SQS.Model;
using DSG.Analaytics.Gateways.WordPress;
using EFO.LD.Core.Constants;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Adestra;
using EFO.LD.Core.Models.Formidable;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Gateways.Adestra;
using EFO.LD.Lambda.Base;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using EFO.LD.Service;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Stripe;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using static Amazon.Lambda.SQSEvents.SQSEvent;
using static EFO.LD.Handlers.AdestraSubmission.Handlers.AdestraSubmissionHandler;
using static System.Net.Mime.MediaTypeNames;

namespace EFO.LD.Handlers.AdestraSubmission.Handlers
{
    public interface IAdestraSubmissionHandler : IHandler
    {
        Task Handle(SQSMessage record, ILambdaContext context, Func<string, string> resetAlarm);
    }

    public class AdestraSubmissionHandler : IAdestraSubmissionHandler
    {
        AmazonSQSClient _client;
        EfoSettings _efoSettings;
        ICmsSiteListSettings _siteListSettings;
        IAdestraGateway _adestraGateway;
        IWordPressGateway _wordPressGateway;
        IAdestraRepository _adestraRepository;
        IAdestraService _adestraService;

        public AdestraSubmissionHandler(
            EfoSettings efoSettings,
            ICmsSiteListSettings siteListSettings,
            IAdestraGateway adestraGateway,
            IWordPressGateway wordPressGateway,
            IAdestraRepository adestraRepository,
            IAdestraService adestraService) 
        {
            _efoSettings = efoSettings;
            _siteListSettings = siteListSettings;
            _adestraGateway = adestraGateway;
            _wordPressGateway = wordPressGateway;
            _adestraRepository = adestraRepository;
            _adestraService = adestraService;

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

            Console.WriteLine($"Start Time Processing Adestra Submission. MesssageId: {record.MessageId}");

            bool isMessageDeleted = false;

            string formId = string.Empty;
            string site = string.Empty;
            string wordpressEndpoint = string.Empty;

            string cq1Answer = string.Empty;
            string cq2Answer = string.Empty;
            int projectId = 0;
            int queryStringFormId = 0;
            
            int approximateReceiveCount = 0;

            DateTime? secondTouchTimestamp = null;
            bool isSecondTouch = false;

            if (record.Attributes.Any())
            {
                string key = "ApproximateReceiveCount";

                if (record.Attributes.TryGetValue(key, out string value))
                {
                    Console.WriteLine($"MesssageId: {record.MessageId} - ApproximateReceiveCount: {value}.");
                    Console.WriteLine($"ApproximateReceiveCount: {value}");
                    approximateReceiveCount = Int32.Parse(value);
                }
                else
                {
                    Console.WriteLine($"MesssageId: {record.MessageId} Key '{key}' not found.");
                }
            }

            var message = JsonConvert.DeserializeObject<AdestraEntryModel>(record.Body);

            if(message == null)
            {
                var sqsMessage = JsonConvert.SerializeObject(record);
                Console.WriteLine($"Error. Invalid message.  {sqsMessage}");
                DeleteMessage(record.ReceiptHandle);
                isMessageDeleted = true;
                return Task.CompletedTask;
            }

            try
            {
                Console.WriteLine($"Email: {message.Email}");
                Console.WriteLine($"Site Endpoint: {message.WordpressEndpoint}");

                IEnumerable<AdestraCampaignModel> secondTouchCampaigns = Enumerable.Empty<AdestraCampaignModel>();

                List<int> secondTouchLaunchIds = new List<int>();

                var lead = _adestraGateway.GetContactByContactId(message.ContactId);

                if (lead != null)
                {
                    var launch = _adestraGateway.GetLaunchByLaunchId(message.LaunchId);

                    if (launch != null)
                    {
                        var adestaCampaign = _adestraGateway.GetCampaignByCampaignId(launch.CampaignId);

                        if (adestaCampaign != null)
                        { 
                            var campaignId = adestaCampaign.ClientRef; // ClientRef is the Campaign ID in convertr
                            projectId = adestaCampaign.ProjectId;

                            // adestra campaign contains 1st touch launch should have 2nd touch
                            if (adestaCampaign.Name.ToLower().Contains("1st touch"))
                            {

                                // get all launchId of adestra campaign with name contains 2nd touch
                                var campaigns = _adestraGateway.GetCampaignListByClientRef(int.Parse(campaignId));

                                if (campaigns.Campaigns.Any())
                                {
                                    // filtered campaigns get 2nd touch only
                                    secondTouchCampaigns = campaigns.Campaigns.Where(w => w.Name.ToLower().Contains("2nd touch")).ToList();

                                    // get the adestra campaign ids with 2nd touch
                                    var ids = secondTouchCampaigns.Select(w => w.Id).Distinct().ToList();

                                    for (int i = 1; i <= 30; i++)
                                    {
                                        // get all 2nd touch launch ids
                                        var launchesIds = _adestraGateway.GetLaunchesByCampaignId(ids, i);

                                        if (launchesIds.Launches.Any())
                                        {
                                            // add all lauchIds into the list
                                            secondTouchLaunchIds.AddRange(launchesIds.Launches.Select(s => s.Id));
                                        }
                                        else
                                        {
                                            break;
                                        }
                                    }

                                    // set the 2nd touch to true
                                    isSecondTouch = true;
                                }
                            }

                            if (campaignId != null)
                            {

                                // Search List via CampaignId Leads List
                                var list = _adestraGateway.GetListByCampaignId(campaignId);

                                if (list != null)
                                {
                                    int workspaceId = 0;

                                    if (message.LinkUrl.ToLower().Contains(SiteConstants.ST))
                                    {
                                        // Workspace Id ST = 25
                                        workspaceId = message.WorkspaceId;
                                        site = SiteConstants.ST;
                                        wordpressEndpoint = message.WordpressEndpoint;
                                        Console.WriteLine($"Site to Endpoint: {wordpressEndpoint}");
                                        _wordPressGateway.SiteSettings = _siteListSettings.Sites.FirstOrDefault(s => s.Id == 1);
                                        _wordPressGateway.GenerateRequestHeaders();
                                    }

                                    if (message.LinkUrl.ToLower().Contains(SiteConstants.EG))
                                    {
                                        // Workpsace Id EG = 26
                                        workspaceId = message.WorkspaceId;
                                        site = SiteConstants.EG;
                                        wordpressEndpoint = message.WordpressEndpoint;
                                        Console.WriteLine($"Site to Endpoint: {wordpressEndpoint}");
                                        _wordPressGateway.SiteSettings = _siteListSettings.Sites.FirstOrDefault(s => s.Id == 2);
                                        _wordPressGateway.GenerateRequestHeaders();
                                    }

                                    if(message.LinkUrl.ToLower().Contains(SiteConstants.TTI))
                                    {
                                        // Workpsace Id TTI = 27
                                        workspaceId = message.WorkspaceId;
                                        site = SiteConstants.TTI;
                                        wordpressEndpoint = message.WordpressEndpoint;
                                        Console.WriteLine($"Site to Endpoint: {wordpressEndpoint}");
                                        _wordPressGateway.SiteSettings = _siteListSettings.Sites.FirstOrDefault(s => s.Id == 3);
                                        _wordPressGateway.GenerateRequestHeaders();
                                    }

                                    var siteLeadsList = list.LeadsList.Where(w => w.WorkspaceId == workspaceId).FirstOrDefault();

                                    if (siteLeadsList != null)
                                    {
                                        // Confirm if contact is in the Campaign Leads List

                                        var leadsInLeadsList = _adestraGateway.GetContactByListIdAndEmail(siteLeadsList.ListId, lead.Email);

                                        if (leadsInLeadsList != null && leadsInLeadsList.contactList.Any())
                                        {

                                            // Extract formId 
                                            if (message.LinkUrl.ToLower().Contains("frm="))
                                            {
                                                var parseFormId = HttpUtility.ParseQueryString(message.LinkUrl.ToString()).Get("frm");

                                                if (parseFormId != null)
                                                {
                                                    queryStringFormId = Int32.Parse(parseFormId);
                                                }
                                            }

                                            // https://app.adestra.com/api/rest/1/events?search:type=click&search:contact_id=52827&search:launch_id=25892&options:include_link_url=true
                                            if (message.LinkUrl.ToLower().Contains("cq1"))
                                            {

                                                var cq1Event = _adestraGateway.GetClickEventsByContactIdAndLaunchId(message.ContactId, message.LaunchId);

                                                var cq1Link = cq1Event.Events.LastOrDefault();

                                                string cq1 = string.Empty;

                                                if (cq1Link != null && cq1Link.LinkUrl.Contains("cq1"))
                                                {
                                                    cq1 = HttpUtility.ParseQueryString(cq1Link.LinkUrl.ToString()).Get("cq1");
                                                }
                                                else
                                                {
                                                    cq1 = HttpUtility.ParseQueryString(message.LinkUrl.ToString()).Get("cq1");
                                                }

                                                if (!string.IsNullOrEmpty(cq1))
                                                {
                                                    cq1Answer = cq1;
                                                }

                                                AdestraEventSearchModel cq2Link = null;

                                                for (int i = 1; i <= 30; i++)
                                                {
                                                    var cq2Event = _adestraGateway.GetClickEventsByContactId(message.ContactId, i);

                                                    if (!cq2Event.Events.Any())
                                                    {
                                                        break;
                                                    }

                                                    var cq2Response = cq2Event.Events
                                                                              .Where(w => w.TimeStamp > cq1Link.TimeStamp && w.LinkUrl.ToLower().Contains("cq2"))
                                                                              .LastOrDefault();

                                                    if (cq2Response != null)
                                                    {
                                                        cq2Link = cq2Response;
                                                    }
                                                }

                                                string cq2 = string.Empty;

                                                if (cq2Link != null && cq2Link.LinkUrl.Contains("cq2"))
                                                {
                                                    cq2 = HttpUtility.ParseQueryString(cq2Link.LinkUrl.ToString()).Get("cq2");
                                                }

                                                if (!string.IsNullOrEmpty(cq2))
                                                {
                                                    cq2Answer = cq2;
                                                }
                                            }

                                            if (message.LinkUrl.ToLower().Contains("cq2"))
                                            {
                                                var cq2Event = _adestraGateway.GetClickEventsByContactIdAndLaunchId(message.ContactId, message.LaunchId);

                                                var cq2Link = cq2Event.Events.LastOrDefault();

                                                string cq2 = string.Empty;

                                                if (cq2Link != null && cq2Link.LinkUrl.Contains("cq2"))
                                                {
                                                    cq2 = HttpUtility.ParseQueryString(cq2Link.LinkUrl.ToString()).Get("cq2");
                                                }
                                                else
                                                {
                                                    cq2 = HttpUtility.ParseQueryString(message.LinkUrl.ToString()).Get("cq2");
                                                }

                                                if (!string.IsNullOrEmpty(cq2))
                                                {
                                                    cq2Answer = cq2;
                                                }

                                                AdestraEventSearchModel cq1Link = null;

                                                for (int i = 1; i <= 30; i++)
                                                {
                                                    var cq1Event = _adestraGateway.GetClickEventsByContactId(message.ContactId, i);

                                                    if (!cq1Event.Events.Any())
                                                    {
                                                        break;
                                                    }

                                                    var cq1Response = cq1Event.Events
                                                                              .Where(w => w.TimeStamp < cq2Link.TimeStamp && w.LinkUrl.ToLower().Contains("cq1"))
                                                                              .LastOrDefault();

                                                    if (cq1Response != null)
                                                    {
                                                        cq1Link = cq1Response;
                                                    }
                                                }

                                                string cq1 = string.Empty;

                                                if (cq1Link != null && cq1Link.LinkUrl.Contains("cq1"))
                                                {
                                                    cq1 = HttpUtility.ParseQueryString(cq1Link.LinkUrl.ToString()).Get("cq1");
                                                }

                                                if (!string.IsNullOrEmpty(cq1))
                                                {
                                                    cq1Answer = cq1;
                                                }
                                            }

                                            if (isSecondTouch && secondTouchLaunchIds.Any())
                                            {

                                                for (int i = 1; i <= 30; i++)
                                                {
                                                    var secondTouchEvents = _adestraGateway.GetEventsByContactIdAndLaunchIds(message.ContactId, i, secondTouchLaunchIds);

                                                    if (!secondTouchEvents.Events.Any())
                                                    {
                                                        break;
                                                    }

                                                    // get the latest link url contains .pdf file which was the downloaded file 
                                                    var secondTouch = secondTouchEvents
                                                                      .Events
                                                                      .Where(w => w.LinkUrl.ToLower().Contains(".pdf"))
                                                                      .LastOrDefault();

                                                    // get second touch timestamp
                                                    if (secondTouch != null)
                                                    {
                                                        secondTouchTimestamp = secondTouch.TimeStamp;
                                                    }
                                                }
                                                
                                            }

                                            // API call to get formId
                                            var searchFormId = _wordPressGateway.SearchCampaignByCampaignId(wordpressEndpoint, $"custom/v1/forms/search/?name={campaignId}");

                                            if (searchFormId.ToString().Contains("error"))
                                            {
                                                Console.WriteLine("No form id found");
                                            }
                                            else
                                            {
                                                formId = JsonConvert.DeserializeObject<string>(searchFormId.ToString());
                                            }

                                            Console.WriteLine($"Site For: [{site}] CampaignId: [{campaignId}] LaunchId: [{message.LaunchId}] Contact Email: [{lead.Email}]");

                                            if (string.IsNullOrEmpty(formId))
                                            {
                                                // Create form form(campaign_id), email, fname, lname, cq1
                                                var formModel = new CreateFormModel()
                                                {
                                                    Name = campaignId,
                                                    FormKey = campaignId,
                                                    Description = $"Form for Campaign {campaignId}"
                                                };

                                                var formPayload = JsonConvert.SerializeObject(formModel);

                                                JToken createdForm = null;

                                                createdForm = _wordPressGateway.WordPressPost(wordpressEndpoint, "frm/v2/forms/", formPayload);

                                                if (createdForm != null)
                                                {
                                                    var newForm = JsonConvert.DeserializeObject<CreateFormResponseModel>(createdForm.ToString());

                                                    // Create form fields

                                                    var formFieldList = new List<FormFieldModel>()
                                                    {
                                                        new FormFieldModel()
                                                        {
                                                            Name = "email",
                                                            FieldKey = $"{newForm.Id}_email",
                                                            Text = "text"
                                                        },

                                                        new FormFieldModel()
                                                        {
                                                            Name = "form_id",
                                                            FieldKey = $"{newForm.Id}_form_id",
                                                            Text = "text"
                                                        },

                                                        new FormFieldModel()
                                                        {
                                                            Name = "firstname",
                                                            FieldKey = $"{newForm.Id}_firstname",
                                                            Text = "text"
                                                        },

                                                        new FormFieldModel()
                                                        {
                                                            Name = "lastname",
                                                            FieldKey = $"{newForm.Id}_lastname",
                                                            Text = "text"
                                                        },

                                                        new FormFieldModel()
                                                        {
                                                            Name = "cq_response1__c",
                                                            FieldKey = $"{newForm.Id}_cq_response1__c",
                                                            Text = "text"
                                                        },

                                                        new FormFieldModel()
                                                        {
                                                            Name = "cq_response2__c",
                                                            FieldKey = $"{newForm.Id}_cq_response2__c",
                                                            Text = "text"
                                                        },

                                                        new FormFieldModel()
                                                        {
                                                            Name = "publisher_created_date__c",
                                                            FieldKey = $"{newForm.Id}_publisher_created_date__c",
                                                            Text = "text"
                                                        },

                                                        new FormFieldModel()
                                                        {
                                                            Name = "asset_downloaded__c",
                                                            FieldKey = $"{newForm.Id}_asset_downloaded__c",
                                                            Text = "text"
                                                        },

                                                        new FormFieldModel()
                                                        {
                                                            Name = "link_url",
                                                            FieldKey = $"{newForm.Id}_link_url",
                                                            Text = "text"
                                                        },

                                                         new FormFieldModel()
                                                         {
                                                            Name = "second_touch_timestamp__c",
                                                            FieldKey = $"{newForm.Id}_second_touch_timestamp__c",
                                                            Text = "text"
                                                         }
                                                    };

                                                    var fields = new CreateFormFieldModel()
                                                    {
                                                        Fields = new List<FormFieldModel>()
                                                    };

                                                    fields.Fields = formFieldList;

                                                    var formFieldPayload = JsonConvert.SerializeObject(fields);

                                                    JToken newFieldsInForm = null;

                                                    newFieldsInForm = _wordPressGateway.WordPressPost(wordpressEndpoint, $"frm/v2/forms/{newForm.Id}/fields", formFieldPayload);

                                                    if (newFieldsInForm != null)
                                                    {
                                                        formId = newForm.Id;
                                                    }
                                                    else
                                                    {
                                                        Console.WriteLine($"Failed - to create Formidable Form Fields. Site [{site}] CampaignId: [{campaignId}] LaunchId: [{message.LaunchId}] Contact Email: [{lead.Email}] FormId: [{newForm.Id}]");
                                                    }
                                                }
                                                else
                                                {
                                                    Console.WriteLine($"Failed - to create Formidable Form. Site [{site}] CampaignId: [{campaignId}] LaunchId: [{message.LaunchId}] Contact Email: [{lead.Email}]");
                                                }
                                            }

                                            if (!string.IsNullOrEmpty(formId))
                                            {
                                                // API call to get Form Fields
                                                JToken jToken = null;

                                                jToken = _wordPressGateway.GetFormFields(wordpressEndpoint, $"frm/v2/forms/{formId}/fields");

                                                if (jToken != null)
                                                {
                                                    var updatedformFieldList = new List<FormFieldModel>();

                                                    var formFields = FormidableFormsHelper.MapFormidableFields(jToken);

                                                    var f_Id = formFields.Where(w => w.Name.ToLower() == "form_id").FirstOrDefault();
                                                    var f_cq1 = formFields.Where(w => w.Name.ToLower() == "cq_response1__c").FirstOrDefault();
                                                    var f_cq2 = formFields.Where(w => w.Name.ToLower() == "cq_response2__c").FirstOrDefault();
                                                    var f_publishedDate = formFields.Where(w => w.Name.ToLower() == "publisher_created_date__c").FirstOrDefault();
                                                    var f_assetDownloaded = formFields.Where(w => w.Name.ToLower() == "asset_downloaded__c").FirstOrDefault();
                                                    var f_linkUrl = formFields.Where(w => w.Name.ToLower() == "link_url").FirstOrDefault();
                                                    var f_2ndTouch = formFields.Where(w => w.Name.ToLower() == "second_touch_timestamp__c").FirstOrDefault();

                                                    if (f_Id == null)
                                                    {
                                                        var u_formId = new FormFieldModel()
                                                        {
                                                            Name = "form_id",
                                                            FieldKey = $"{formId}_form_id",
                                                            Text = "text"
                                                        };

                                                        updatedformFieldList.Add(u_formId);
                                                    }

                                                    if (f_cq1 == null)
                                                    {
                                                        var u_cq1 = new FormFieldModel()
                                                        {
                                                            Name = "cq_response1__c",
                                                            FieldKey = $"{formId}_cq_response1__c",
                                                            Text = "text"
                                                        };

                                                        updatedformFieldList.Add(u_cq1);
                                                    }

                                                    if (f_cq2 == null)
                                                    {
                                                        var u_cq2 = new FormFieldModel()
                                                        {
                                                            Name = "cq_response2__c",
                                                            FieldKey = $"{formId}_cq_response2__c",
                                                            Text = "text"
                                                        };

                                                        updatedformFieldList.Add(u_cq2);
                                                    }

                                                    if (f_publishedDate == null)
                                                    {
                                                        var u_pdate = new FormFieldModel()
                                                        {
                                                            Name = "publisher_created_date__c",
                                                            FieldKey = $"{formId}_publisher_created_date__c",
                                                            Text = "text"
                                                        };

                                                        updatedformFieldList.Add(u_pdate);
                                                    }

                                                    if (f_assetDownloaded == null)
                                                    {
                                                        var u_assetDownloaded = new FormFieldModel()
                                                        {
                                                            Name = "asset_downloaded__c",
                                                            FieldKey = $"{formId}_asset_downloaded__c",
                                                            Text = "text"
                                                        };

                                                        updatedformFieldList.Add(u_assetDownloaded);
                                                    }

                                                    if (f_linkUrl == null)
                                                    {
                                                        var u_linkUrl = new FormFieldModel()
                                                        {
                                                            Name = "link_url",
                                                            FieldKey = $"{formId}_link_url",
                                                            Text = "text"
                                                        };

                                                        updatedformFieldList.Add(u_linkUrl);
                                                    }

                                                    if (f_2ndTouch == null)
                                                    {
                                                        var u_2ndTouch = new FormFieldModel()
                                                        {
                                                            Name = "second_touch_timestamp__c",
                                                            FieldKey = $"{formId}_second_touch_timestamp__c",
                                                            Text = "text"
                                                        };

                                                        updatedformFieldList.Add(u_2ndTouch);
                                                    }

                                                    if (updatedformFieldList.Any())
                                                    {
                                                        // update this fields in formidable

                                                        var fields = new CreateFormFieldModel()
                                                        {
                                                            Fields = new List<FormFieldModel>()
                                                        };

                                                        fields.Fields = updatedformFieldList;

                                                        var updatedFieldPayload = JsonConvert.SerializeObject(fields);

                                                        JToken updatedFieldsInForm = null;

                                                        updatedFieldsInForm = _wordPressGateway.WordPressPost(wordpressEndpoint, $"frm/v2/forms/{formId}/fields", updatedFieldPayload);

                                                        if (updatedFieldsInForm != null)
                                                        {
                                                            Console.WriteLine($"Successfully - updated Formidable Form Fields. Site [{site}] CampaignId: [{campaignId}] LaunchId: [{message.LaunchId}] Contact Email: [{lead.Email}] FormId: [{formId}]");
                                                        }
                                                    }

                                                    if (formFields.Any())
                                                    {
                                                        var postFields = new PostFieldModel();
                                                        postFields.FormId = queryStringFormId.ToString();
                                                        postFields.Email = lead.Email;
                                                        postFields.LastName = lead.LastName;
                                                        postFields.FirstName = lead.FirstName;
                                                        postFields.PublisherCreatedDate = DateTime.UtcNow;
                                                        postFields.AssetDownloaded = string.Empty;
                                                        postFields.SecondTouchTimestamp = secondTouchTimestamp;

                                                        var link = message.LinkUrl.Split("/?ddg");

                                                        postFields.LinkUrl = link[0] != null ? link[0] : string.Empty;

                                                        if (!string.IsNullOrEmpty(cq1Answer))
                                                        {
                                                            postFields.Cq1 = cq1Answer;
                                                        }

                                                        if (!string.IsNullOrEmpty(cq2Answer))
                                                        {
                                                            postFields.Cq2 = cq2Answer;
                                                        }

                                                        var payload = PropertyHelper.GetObjectJson(postFields, Convert.ToInt32(formId));

                                                        var serializedPayload = JsonConvert.SerializeObject(payload);

                                                        // API call to post data to Form Fields

                                                        JToken published = null;

                                                        if (payload != null)
                                                        {
                                                            if (!string.IsNullOrEmpty(serializedPayload))
                                                            {
                                                                published = _wordPressGateway.WordPressPost(wordpressEndpoint, "frm/v2/entries", serializedPayload);
                                                            }
                                                        }

                                                        if (published != null && published.HasValues && !published.ToString().ToLower().Contains("error"))
                                                        {
                                                            Console.WriteLine($"Published to [{site}] CampaignId: [{campaignId}] LaunchId: [{message.LaunchId}] Contact Email: [{lead.Email}] FormId: [{formId}]");

                                                            // Delete message if successfully published
                                                            DeleteMessage(record.ReceiptHandle);

                                                            isMessageDeleted = true;

                                                            Console.WriteLine($"Done deleting queue. ContactId: [{message.ContactId}] LaunchId: [{message.LaunchId}]");
                                                        }
                                                        else
                                                        {
                                                            Console.WriteLine($"Failed - Published to [{site}] CampaignId: [{campaignId}] LaunchId: [{message.LaunchId}] Contact Email: [{lead.Email}] FormId: [{formId}]");
                                                        }
                                                    }
                                                    else
                                                    {
                                                        Console.WriteLine($"Failed - No Form Fields - Site For: [{site}] CampaignId: [{campaignId}] LaunchId: [{message.LaunchId}] Contact Email: [{lead.Email}] FormId: [{formId}]");
                                                    }
                                                }
                                                else
                                                {
                                                    Console.WriteLine($"Failed - No JToken - Site For: [{site}] CampaignId: [{campaignId}] LaunchId: [{message.LaunchId}] Contact Email: [{lead.Email}] FormId: [{formId}]");
                                                }
                                            }
                                        }
                                        else
                                        {
                                            Console.WriteLine($"Email: [{lead.Email}] Failed - Contact was not found in {campaignId} Leads List");
                                        }
                                    }
                                    else
                                    {
                                        Console.WriteLine($"Email: [{lead.Email}] Failed - Workspace {workspaceId} dont exist");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine($"Email: [{lead.Email}] Failed - No {campaignId} Leads List");
                                }
                            }
                            else
                            {
                                Console.WriteLine($"Email: [{lead.Email}] Failed - No campaign id found in adestra");
                            }
                        }
                        else
                        {
                            Console.WriteLine($"Email: [{lead.Email}] Failed - No campaign result in adestra");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Email: [{lead.Email}] Failed - No launch result in adestra");
                    }
                }
                else
                {
                    Console.WriteLine($"Failed - No contact result in adestra");
                }

                // send to DLQ
                var getLatestWPSettings = _adestraRepository.GetLatestWPSetting();

                if (getLatestWPSettings != null && getLatestWPSettings.ApproximateReceiveCount.HasValue && getLatestWPSettings.ApproximateReceiveCount.Value == approximateReceiveCount && !isMessageDeleted)
                {
                    Console.WriteLine($"MesssageId: {record.MessageId} ApproximateReceiveCount: {approximateReceiveCount} WPSettings ARC: {getLatestWPSettings.ApproximateReceiveCount.Value}");
                    Console.WriteLine($"Sending to {_efoSettings.AdestraDLQUrl}");

                    _adestraService.PublishAdestraDLQEntry(message).GetAwaiter().GetResult();

                    Console.WriteLine($"Successfully published to AdestraDLQ MesssageId: {record.MessageId} ContactId: {message.ContactId} LaunchId: {message.LaunchId} LinkUrl: {message.LinkUrl}");

                    // Delete this message if published to DLQ successfully
                    DeleteMessage(record.ReceiptHandle);

                    Console.WriteLine($"Done deleting queue. ContactId: [{message.ContactId}] LaunchId: [{message.LaunchId}]");
                }

                stopWatch.Stop();

                TimeSpan ts = stopWatch.Elapsed;

                // Format and display the TimeSpan value
                string elapsedTime = String.Format("{0:00}:{1:00}:{2:00}.{3:00}", ts.Hours, ts.Minutes, ts.Seconds, ts.Milliseconds / 10);

                Console.WriteLine($"Done Processing Adestra Submission: {elapsedTime}");
            }
            catch(Exception ex)
            {
                var messageRequest = new SendMessageRequest(_efoSettings.AdestraQueueUrl, record.Body);
                _client.SendMessageAsync(messageRequest).GetAwaiter().GetResult();

                stopWatch.Stop();
                TimeSpan ts = stopWatch.Elapsed;
                // Format and display the TimeSpan value
                string elapsedTime = String.Format("{0:00}:{1:00}:{2:00}.{3:00}", ts.Hours, ts.Minutes, ts.Seconds, ts.Milliseconds / 10);

                var errrorMessage = (ex is RestServerSideException) ? $"{((RestServerSideException)ex).Content}. status[{((RestServerSideException)ex).HttpCode}]. {ex.Message}" : ex.Message;
                Console.WriteLine($"Error executing record[{JsonConvert.SerializeObject(record)}]. Exception: {errrorMessage}, StackTrace: {ex.StackTrace}]");
            }

            //if (!isMessageDeleted)
            //{
            //    var messageRequest = new SendMessageRequest(_efoSettings.AdestraQueueUrl, record.Body);
            //    _client.SendMessageAsync(messageRequest).GetAwaiter().GetResult();

            //    Console.WriteLine($"requeue record: {record.Body}");
            //}

            return Task.CompletedTask;
        }

        private void DeleteMessage(string receiptHandle)
        {
            DeleteMessageRequest request = new DeleteMessageRequest();

            _client.DeleteMessageAsync(new DeleteMessageRequest
            {
                QueueUrl = _efoSettings.AdestraQueueUrl,
                ReceiptHandle = receiptHandle
            });
        }
    }
}
