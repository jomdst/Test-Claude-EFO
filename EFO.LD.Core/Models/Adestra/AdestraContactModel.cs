using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.Adestra
{
    public class AdestraContactListModel
    {
        [JsonProperty(PropertyName = "contacts")]
        public IEnumerable<AdestraContactModel> contactList { get; set; }
    }

    public class AdestraContactModel
    {
        [JsonProperty(PropertyName = "id")]
        public int ContactId { get; set; }

        [JsonProperty(PropertyName = "email")]
        public string Email { get; set; }

        [JsonProperty(PropertyName = "first_name")]
        public string FirstName { get; set; }

        [JsonProperty(PropertyName = "last_name")]
        public string LastName { get; set; }

        [JsonProperty(PropertyName = "employees")]
        public string Employees { get; set; }

        [JsonProperty(PropertyName = "job_title")]
        public string JobTitle { get; set; }

        [JsonProperty(PropertyName = "state")]
        public string State { get; set; }

        [JsonProperty(PropertyName = "city")]
        public string City { get; set; }

        [JsonProperty(PropertyName = "unique_url")]
        public string UniqueUrl { get; set; }

        [JsonProperty(PropertyName = "address")]
        public string Address { get; set; }

        [JsonProperty(PropertyName = "company")]
        public string Company { get; set; }

        [JsonProperty(PropertyName = "web_site")]
        public string Website { get; set; }

        [JsonProperty(PropertyName = "country")]
        public string Country { get; set; }

        [JsonProperty(PropertyName = "job_function")]
        public string JobFunction { get; set; }

        [JsonProperty(PropertyName = "post_code")]
        public string PostCode { get; set; }

        [JsonProperty(PropertyName = "industry")]
        public string Industry { get; set; }

        [JsonProperty(PropertyName = "sub_market")]
        public string SubMarket { get; set; }

        [JsonProperty(PropertyName = "job_level")]
        public string JobLevel { get; set; }

        [JsonProperty(PropertyName = "opt_in")]
        public string OptIn { get; set; }

        [JsonProperty(PropertyName = "created")]
        public DateTime? DateCreated { get; set; }

    }
}
