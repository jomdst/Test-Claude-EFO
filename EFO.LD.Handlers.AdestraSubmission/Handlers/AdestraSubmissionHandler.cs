using Amazon.Lambda.Core;
using Amazon.Lambda.SQSEvents;
using Amazon.Runtime.Internal.Util;
using Amazon.SQS.Model;
using DSG.Analaytics.Gateways.WordPress;
using EFO.LD.Core.Constants;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models.Adestra;
using EFO.LD.Core.Models.Formidable;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Gateways.Adestra;
using EFO.LD.Lambda.Base;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Stripe;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Linq;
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
        Task Handle(Func<string, string> resetAlarm);
    }

    public class AdestraSubmissionHandler : IAdestraSubmissionHandler
    {
        EfoSettings _efoSettings;
        ICmsSiteListSettings _siteListSettings;
        IAdestraGateway _adestraGateway;
        IWordPressGateway _wordPressGateway;
        IAdestraRepository _adestraRepository;

        public AdestraSubmissionHandler(
            EfoSettings efoSettings,
            ICmsSiteListSettings siteListSettings,
            IAdestraGateway adestraGateway,
            IWordPressGateway wordPressGateway,
            IAdestraRepository adestraRepository) 
        {
            _efoSettings = efoSettings;
            _siteListSettings = siteListSettings;
            _adestraGateway = adestraGateway;
            _wordPressGateway = wordPressGateway;
            _adestraRepository = adestraRepository;
        }

        public Task Handle(Func<string, string> resetAlarm)
        {
            Console.WriteLine($"Initializing Adestra Handler");

            var adestraConfig = _adestraRepository.GetLatestConfiguration();

            if(adestraConfig == null)
            {
                Console.WriteLine($"Create new adestra configuration");
            }

            int take = 0;
            int skip = 0;
            int pagination = 0;

            string formId = string.Empty;
            string site = string.Empty;
            string wordpressEndpoint = string.Empty;

            int pageResult = 0;

            if (adestraConfig != null) 
            {
                if(adestraConfig.PageResult == 250 && adestraConfig.Skip == 250)
                {
                    pagination = adestraConfig.Pagination + 1;
                    skip = 0;
                    take = 50;                
                }
                else
                {
                    pagination = adestraConfig.Pagination;
                    // Skip item take done to iterate
                    if (adestraConfig.Skip == 0)
                    {
                        skip = adestraConfig.Take; 
                    }
                    else
                    {
                        skip = adestraConfig.Skip;
                    }    

                    take = 50; // always take 50
                }

                // Max page result in adestra is 250
                if (skip >= 200)
                {
                    take = 50;
                }

                Console.WriteLine($"Pagination = [{pagination}] Take = [{take}] Skip = [{skip}]");

                var adestraPayload = new AdestraEventSearchRequestModel()
                {
                    SearchTypes = new List<string>()
                    {
                        "click"
                    },
                    Pagination = pagination
                };

                Console.WriteLine($"API Call Adestra Events");

                var events = _adestraGateway.GetEvents(adestraPayload);

                // Check workspace query in the database
                var workspace = _adestraRepository.GetAllWorkspace();

                if (events.Events.Any())
                {
                    pageResult = events.Events.Count();

                    if (take > 0)
                    {
                        events.Events = events.Events.Skip(skip).Take(take);
                    }

                    if (events.Events.Any())
                    {

                        foreach (var contact in events.Events)
                        {

                            if (contact.LinkUrl.EndsWith("/"))
                            {
                                // skip this to filter out the adestra api
                                Console.WriteLine($"Skip This Url: {contact.LinkUrl}");
                                continue;
                            }

                            string cq1Answer = string.Empty;
                            string cq2Answer = string.Empty;
                            int projectId = 0;
                            int queryStringFormId = 0;

                            var lead = _adestraGateway.GetContactByContactId(contact.ContactId);

                            if(lead != null)
                            {
                                var launch = _adestraGateway.GetLaunchByLaunchId(contact.LaunchId);

                                if(launch != null)
                                {
                                    var adestaCampaign = _adestraGateway.GetCampaignByCampaignId(launch.CampaignId);

                                    if(adestaCampaign != null)
                                    {
                                        var campaignId = adestaCampaign.ClientRef; //adestaCampaign.Name.Split(' ')[0];
                                        projectId = adestaCampaign.ProjectId.Value;

                                        if(campaignId != null)
                                        {

                                            // Search List via CampaignId Leads List
                                            var list = _adestraGateway.GetListByCampaignId(campaignId);

                                            if(list != null)
                                            {
                                                int workspaceId = 0;

                                                if (contact.LinkUrl.ToLower().Contains(SiteConstants.ST))
                                                {
                                                    // Workspace Id ST = 25
                                                    workspaceId = (int)workspace.Where(w => w.SiteName.ToLower() == SiteConstants.ST).Select(s => s.WorkspaceId).FirstOrDefault();
                                                    site = SiteConstants.ST;
                                                    wordpressEndpoint = _efoSettings.STWordpressUrl;
                                                    Console.WriteLine($"Site to Endpoint: {wordpressEndpoint}");
                                                    _wordPressGateway.SiteSettings = _siteListSettings.Sites.FirstOrDefault(s => s.Id == 1);
                                                    _wordPressGateway.GenerateRequestHeaders();
                                                }

                                                if (contact.LinkUrl.ToLower().Contains(SiteConstants.EG))
                                                {
                                                    // Workpsace Id EG = 26
                                                    workspaceId = (int)workspace.Where(w => w.SiteName.ToLower() == SiteConstants.EG).Select(s => s.WorkspaceId).FirstOrDefault();
                                                    site = SiteConstants.EG;
                                                    wordpressEndpoint = _efoSettings.EGWordpressUrl;
                                                    Console.WriteLine($"Site to Endpoint: {wordpressEndpoint}");
                                                    _wordPressGateway.SiteSettings = _siteListSettings.Sites.FirstOrDefault(s => s.Id == 2);
                                                    _wordPressGateway.GenerateRequestHeaders();
                                                }

                                                var siteLeadsList = list.LeadsList.Where(w => w.WorkspaceId == workspaceId).FirstOrDefault();

                                                if(siteLeadsList != null)
                                                {
                                                    // Confirm if contact is in the Campaign Leads List

                                                    var leadsInLeadsList = _adestraGateway.GetContactByListIdAndEmail(siteLeadsList.Id, lead.Email);

                                                    if (leadsInLeadsList != null && leadsInLeadsList.contactList.Any())
                                                    {

                                                        // Extract formId 
                                                        if(contact.LinkUrl.ToLower().Contains("frm="))
                                                        {
                                                            var parseFormId = HttpUtility.ParseQueryString(contact.LinkUrl.ToString()).Get("frm");

                                                            if(parseFormId != null)
                                                            {
                                                                queryStringFormId = Int32.Parse(parseFormId);
                                                            }
                                                        }

                                                        // https://app.adestra.com/api/rest/1/events?search:type=click&search:contact_id=52827&search:launch_id=25892&options:include_link_url=true
                                                        if (contact.LinkUrl.ToLower().Contains("cq1"))
                                                        {

                                                            var cq1Event = _adestraGateway.GetEventsByContactIdAndLaunchId(contact.ContactId, contact.LaunchId);

                                                            var cq1Link = cq1Event.Events.LastOrDefault();

                                                            string cq1 = string.Empty;

                                                            if (cq1Link != null && cq1Link.LinkUrl.Contains("cq1"))
                                                            {
                                                                cq1 = HttpUtility.ParseQueryString(cq1Link.LinkUrl.ToString()).Get("cq1");
                                                            }
                                                            else
                                                            {
                                                                cq1 = HttpUtility.ParseQueryString(contact.LinkUrl.ToString()).Get("cq1");
                                                            }

                                                            if(!string.IsNullOrEmpty(cq1))
                                                            {
                                                                cq1Answer = cq1;
                                                            }

                                                            AdestraSearchModel cq2Link = null;

                                                            int counter = 1;
                                                            for (int i = 1; i <= 15; i++)
                                                            {
                                                                var cq2Event = _adestraGateway.GetEventsByContactId(contact.ContactId, i);
                                                                
                                                                if(!cq2Event.Events.Any())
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

                                                        if (contact.LinkUrl.ToLower().Contains("cq2"))
                                                        {
                                                            var cq2Event = _adestraGateway.GetEventsByContactIdAndLaunchId(contact.ContactId, contact.LaunchId);

                                                            var cq2Link = cq2Event.Events.LastOrDefault();

                                                            string cq2 = string.Empty;

                                                            if (cq2Link != null && cq2Link.LinkUrl.Contains("cq2"))
                                                            {
                                                                cq2 = HttpUtility.ParseQueryString(cq2Link.LinkUrl.ToString()).Get("cq2");
                                                            }
                                                            else
                                                            {
                                                                cq2 = HttpUtility.ParseQueryString(contact.LinkUrl.ToString()).Get("cq2");
                                                            }

                                                            if(!string.IsNullOrEmpty(cq2))
                                                            {
                                                                cq2Answer = cq2;
                                                            }

                                                            AdestraSearchModel cq1Link = null;

                                                            int counter = 1;
                                                            for (int i = 1; i <= 15; i++)
                                                            {
                                                                var cq1Event = _adestraGateway.GetEventsByContactId(contact.ContactId, i);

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

                                                        // API call to get formId
                                                        var searchFormId = _wordPressGateway.SearchCampaignByCampaignId(wordpressEndpoint, $"custom/v1/forms/search/?name={campaignId}");

                                                        if(searchFormId.ToString().Contains("error"))
                                                        {
                                                            Console.WriteLine("No form id found");
                                                        }
                                                        else
                                                        {
                                                            formId = JsonConvert.DeserializeObject<string>(searchFormId.ToString());
                                                        }

                                                        Console.WriteLine($"Site For: [{site}] CampaignId: [{campaignId}] LaunchId: [{contact.LaunchId}] Contact Email: [{lead.Email}]");

                                                        if(string.IsNullOrEmpty(formId))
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
                                                                        Name = "form_id",
                                                                        FieldKey = $"{newForm.Id}_form_id",
                                                                        Text = "text"
                                                                    },

                                                                    new FormFieldModel()
                                                                    {
                                                                        Name = "email",
                                                                        FieldKey = $"{newForm.Id}_email",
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

                                                                if(newFieldsInForm != null)
                                                                {
                                                                    formId = newForm.Id;
                                                                }
                                                                else
                                                                {
                                                                    Console.WriteLine($"Failed - to create Formidable Form Fields. Site [{site}] CampaignId: [{campaignId}] LaunchId: [{contact.LaunchId}] Contact Email: [{lead.Email}] FormId: [{newForm.Id}]");
                                                                }
                                                            }
                                                            else
                                                            {
                                                                Console.WriteLine($"Failed - to create Formidable Form. Site [{site}] CampaignId: [{campaignId}] LaunchId: [{contact.LaunchId}] Contact Email: [{lead.Email}]");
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

                                                                if(updatedformFieldList.Any())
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

                                                                    if(updatedFieldsInForm != null)
                                                                    {
                                                                        Console.WriteLine($"Successfully - updated Formidable Form Fields. Site [{site}] CampaignId: [{campaignId}] LaunchId: [{contact.LaunchId}] Contact Email: [{lead.Email}] FormId: [{formId}]");
                                                                    }
                                                                }

                                                                if (formFields.Any())
                                                                {
                                                                    var postFields = new PostFieldModel();
                                                                    postFields.FormId = queryStringFormId.ToString();
                                                                    postFields.Email = lead.Email;
                                                                    postFields.LastName = lead.LastName;
                                                                    postFields.FirstName = lead.FirstName;
                                                                    postFields.PublisherCreatedDate = DateTime.Now;

                                                                    if(!string.IsNullOrEmpty(cq1Answer))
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

                                                                    if (published != null && !published.ToString().ToLower().Contains("error"))
                                                                    {
                                                                        Console.WriteLine($"Published to [{site}] CampaignId: [{campaignId}] LaunchId: [{contact.LaunchId}] Contact Email: [{lead.Email}] FormId: [{formId}]");
                                                                    }
                                                                    else
                                                                    {
                                                                        Console.WriteLine($"Failed - Published to [{site}] CampaignId: [{campaignId}] LaunchId: [{contact.LaunchId}] Contact Email: [{lead.Email}] FormId: [{formId}]");
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    Console.WriteLine($"Failed - No Form Fields - Site For: [{site}] CampaignId: [{campaignId}] LaunchId: [{contact.LaunchId}] Contact Email: [{lead.Email}] FormId: [{formId}]");
                                                                }
                                                            }
                                                            else
                                                            {
                                                                Console.WriteLine($"Failed - No JToken - Site For: [{site}] CampaignId: [{campaignId}] LaunchId: [{contact.LaunchId}] Contact Email: [{lead.Email}] FormId: [{formId}]");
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
                        }

                        // Add adestra configuration

                        if(adestraConfig != null && events.Events.Any())
                        {

                            var newConfig = new AdestraConfigurationDto();
                           
                            newConfig.Pagination = pagination;
                            newConfig.Take = take;
                            
                            if(adestraConfig.Pagination == pagination)
                            {
                                newConfig.Skip = take + skip;
                            }
                            else
                            {
                                newConfig.Skip = skip;
                            }
                            
                            newConfig.PageResult = pageResult;
                            newConfig.JsonResult = JsonConvert.SerializeObject(events.Events);
                            newConfig.IsDeleted = false;

                            var config = _adestraRepository.CreateConfiguration(newConfig);

                            if(config != null)
                            {
                                // Success log
                                Console.WriteLine($"Successfully Added Adestra config");
                            }
                            else
                            {
                                // Error log
                                Console.WriteLine($"Failed Added Adestra config");
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine($"No Event is trigger");
                    }
                }
                else
                {
                    Console.WriteLine($"No Result");

                    adestraConfig.IsDeleted = true;

                    var updatedConfig = _adestraRepository.UpdateConfiguration(adestraConfig);

                    if (updatedConfig != null)
                    {
                        Console.WriteLine($"Set this pagination: [{pagination}] to isdeleted setting back to previous pagination.");
                    }
                    else
                    {
                        Console.WriteLine($"Failed to update pagination: [{pagination}] to isdeleted.");
                    }
                }
            }

            Console.WriteLine($"Done Processing Adestra Events");

            return Task.CompletedTask;
        }
    }
}
