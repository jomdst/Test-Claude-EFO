using Amazon.Lambda.Core;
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
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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

            int pageSize = 0;
            bool skipPagination = false;

            string formId = string.Empty;
            string site = string.Empty;
            string wordpressEndpoint = string.Empty;

            bool isCustomQuestion = false;

            if (adestraConfig != null) 
            {
                if(adestraConfig.PageResult == 250)
                {
                    pageSize = adestraConfig.PageSize + 1;
                }
                else
                {
                    pageSize = adestraConfig.PageSize;
                    skipPagination = true;
                }

                Console.WriteLine($"PageSize = {pageSize}");

                var adestraPayload = new AdestraEventSearchRequestModel()
                {
                    SearchTypes = new List<string>()
                    {
                        "click"
                    },
                    Pagination = pageSize
                };

                Console.WriteLine($"API Call Adestra Events");

                var events = _adestraGateway.GetEvents(adestraPayload);

                if(events.Events.Any())
                {
                    int pageResult = events.Events.Count();

                    if (skipPagination)
                    {
                        events.Events = events.Events.Skip(adestraConfig.PageResult);
                    }

                    if (events.Events.Any())
                    {

                        foreach (var contact in events.Events)
                        {

                            string cq1Answer = string.Empty;
                            string cq2Answer = string.Empty;

                            var lead = _adestraGateway.GetContactByContactId(contact.ContactId);

                            if(lead != null)
                            {
                                var launch = _adestraGateway.GetLaunchByLaunchId(contact.LaunchId);

                                if(launch != null)
                                {
                                    var adestaCampaign = _adestraGateway.GetCampaignByCampaignId(launch.CampaignId);

                                    if(adestaCampaign != null)
                                    {
                                        var campaignId = adestaCampaign.Name.Split(' ')[0];

                                        if(campaignId != null)
                                        {
                                            // Check workspace query in the database
                                            var workspace = _adestraRepository.GetAllWorkspace();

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
                                                    workspaceId = (int)workspace.Where(w => w.SiteName.ToLower() == SiteConstants.EG).Select(s => s.WorkspaceId).FirstOrDefault(); ;
                                                    site = SiteConstants.EG;
                                                    wordpressEndpoint = _efoSettings.EGWordpressUrl;
                                                    Console.WriteLine($"Site to Endpoint: {wordpressEndpoint}");
                                                    _wordPressGateway.SiteSettings = _siteListSettings.Sites.FirstOrDefault(s => s.Id == 2);
                                                    _wordPressGateway.GenerateRequestHeaders();
                                                }

                                                // https://app.adestra.com/api/rest/1/events?search:type=click&search:contact_id=52827&search:launch_id=25892&options:include_link_url=true
                                                if (contact.LinkUrl.ToLower().Contains("cq1"))
                                                {
                                                    var cq1Event = _adestraGateway.GetEventsByContactIdAndLaunchId(contact.ContactId, contact.LaunchId);

                                                    var cq1Link = cq1Event.Events.FirstOrDefault();

                                                    string[]? cq1;

                                                    if (cq1Link != null && cq1Link.LinkUrl.Contains("cq1"))
                                                    {
                                                        cq1 = cq1Link.LinkUrl.Split("cq1=");
                                                    }
                                                    else
                                                    {
                                                        cq1 = contact.LinkUrl.Split("cq1=");
                                                    }
                                                    
                                                    isCustomQuestion = true;
                                                    cq1Answer = cq1[1];
                                                }

                                                if (contact.LinkUrl.ToLower().Contains("cq2"))
                                                {
                                                    var cq2Event = _adestraGateway.GetEventsByContactIdAndLaunchId(contact.ContactId, contact.LaunchId);

                                                    var cq2Link = cq2Event.Events.FirstOrDefault();

                                                    string[]? cq2;

                                                    if (cq2Link != null && cq2Link.LinkUrl.Contains("cq2"))
                                                    {
                                                        cq2 = cq2Link.LinkUrl.Split("cq2=");
                                                    }
                                                    else
                                                    {
                                                        cq2 = contact.LinkUrl.Split("cq2=");
                                                    }

                                                    isCustomQuestion = true;
                                                    cq2Answer = cq2[2];
                                                }

                                                var siteLeadsList = list.LeadsList.Where(w => w.WorkspaceId == workspaceId).FirstOrDefault();

                                                if(siteLeadsList != null)
                                                {
                                                    // Confirm if contact is in the Campaign Leads List

                                                    var leadsInLeadsList = _adestraGateway.GetContactByListIdAndEmail(siteLeadsList.Id, lead.Email);

                                                    if (leadsInLeadsList != null && leadsInLeadsList.contactList.Any())
                                                    {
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
                                                                    //new FormFieldModel()                                                                  new FormFieldModel()
                                                                    //{
                                                                    //    Name = "form_id",
                                                                    //    FieldKey = $"{newForm.Id}_form_id",
                                                                    //    Text = "text"
                                                                    //},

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
                                                                    }
                                                                };

                                                                var fields = new CreateFormFieldModel()
                                                                {
                                                                    Fields = new List<FormFieldModel>()
                                                                };

                                                                if(!string.IsNullOrEmpty(cq1Answer))
                                                                {
                                                                    var cq1Field = new FormFieldModel()
                                                                    {
                                                                        Name = "cq_response1__c",
                                                                        FieldKey = $"{newForm.Id}_cq_response1__c",
                                                                        Text = "text"
                                                                    };

                                                                    formFieldList.Add(cq1Field);
                                                                }

                                                                if (!string.IsNullOrEmpty(cq2Answer))
                                                                {
                                                                    var cq2Field = new FormFieldModel()
                                                                    {
                                                                        Name = "cq_response2__c",
                                                                        FieldKey = $"{newForm.Id}_cq_response2__c",
                                                                        Text = "text"
                                                                    };

                                                                    formFieldList.Add(cq2Field);
                                                                }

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
                                                                var formFields = FormidableFormsHelper.MapFormidableFields(jToken);

                                                                if (formFields.Any())
                                                                {
                                                                    var postFields = new PostFieldModel();
                                                                    postFields.FormId = formId;
                                                                    postFields.Email = lead.Email;
                                                                    postFields.LastName = lead.LastName;
                                                                    postFields.FirstName = lead.FirstName;

                                                                    if(!string.IsNullOrEmpty(cq1Answer))
                                                                    {
                                                                        postFields.cq1 = cq1Answer;
                                                                    }

                                                                    if (!string.IsNullOrEmpty(cq2Answer))
                                                                    {
                                                                        postFields.cq2 = cq2Answer;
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

                                                                    if (published != null)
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

                        // Update adestra configuration

                        if(adestraConfig != null && events.Events.Any())
                        {
                            int totalPageResult = 0;

                            var newConfig = new AdestraConfigurationDto();
                            
                            if(pageResult < 250)
                            {
                                totalPageResult = pageResult;
                            }
                            else if (pageResult == 250)
                            {
                                totalPageResult = pageResult;
                            }

                            newConfig.PageSize = pageSize;
                            newConfig.PageResult = totalPageResult;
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
                    Console.WriteLine($"No Event is trigger");
                }
            }

            Console.WriteLine($"Done Processing Adestra Events");

            return Task.CompletedTask;
        }
    }
}
