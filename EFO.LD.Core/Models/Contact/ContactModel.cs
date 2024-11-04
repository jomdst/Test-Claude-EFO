using Microsoft.Extensions.Primitives;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.Contact
{
    public class ContactRequestModel
    {
        public long CampaignId { get; set; }
        public string Email { get; set; }
    }

    public class ContactResponseModel
    {
        public ContactModel Contact { get; set; }
    }

    public class ContactModel
    {
        public dynamic JsonResponse { get; set; }
        public long CampaignId { get; set; }
        public long Id { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string State { get; set; }
        public string PostCode { get; set; }
        public string Telephone { get; set; }
        public string CompanyName { get; set; }
        public string CompanySize { get; set; }
        public string CompanyRevenue { get; set; }
        public string Industry { get; set; }
        public string JobTitle { get; set; }
        [JsonProperty(PropertyName = "job_level__c")]
        public string JobLevel { get; set; }
        [JsonProperty(PropertyName = "linkedinurl__c")]
        public string LinkedInUrl { get; set; }
        [JsonProperty(PropertyName = "companysize_validation")]
        public string CompanySizeValidation { get; set; }
        [JsonProperty(PropertyName = "companyrevenue_validation")]
        public string CompanyRevenueValidation { get; set; }
    }
}
