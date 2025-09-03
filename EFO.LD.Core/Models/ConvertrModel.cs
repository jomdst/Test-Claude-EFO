using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace EFO.LD.Core.Models.Convertr
{
    public class Form
    {
        [JsonProperty(PropertyName = "id")]
        public int Id { get; set; }

        [JsonProperty(PropertyName = "name")]
        public string Name { get; set; }

        [JsonProperty(PropertyName = "slug")]
        public string Slug { get; set; }

        [JsonProperty(PropertyName = "inputs")]
        public List<FormInput> Inputs { get; set; }

        [JsonProperty(PropertyName = "javascript")]
        public string Javascript { get; set; }
    }

    public class FormInput
    {
        [JsonProperty(PropertyName = "id")]
        public int Id { get; set; }

        [JsonProperty(PropertyName = "name")]
        public string Name { get; set; }

        [JsonProperty(PropertyName = "type")]
        public string Type { get; set; }

        [JsonProperty(PropertyName = "inputLabel")]
        public string InputLabel { get; set; }

        [JsonProperty(PropertyName = "position")]
        public int Position { get; set; }

        [JsonProperty(PropertyName = "required")]
        public bool Required { get; set; }

        [JsonProperty(PropertyName = "enabled")]
        public bool Enabled { get; set; }

        [JsonProperty(PropertyName = "visible")]
        public bool Visible { get; set; }

        [JsonProperty(PropertyName = "defaultValue")]
        public string DefaultValue { get; set; }

        [JsonProperty(PropertyName = "options")]
        public List<ConvertrDictionary> Options { get; set; }

        [JsonProperty(PropertyName = "choices")]
        public List<ConvertrDictionary> Choices { get; set; }
    }

    public class ConvertrDictionary
    {
        [JsonProperty(PropertyName = "key")]
        public string Key { get; set; }

        [JsonProperty(PropertyName = "value")]
        public string Value { get; set; }
    }

    public class FormCampaign
    {
        [JsonProperty(PropertyName = "id")]
        public int Id { get; set; }

        [JsonProperty(PropertyName = "form")]
        public string Form { get; set; }
    }

    public class DDJLinks
    {
        public IEnumerable<Formlinks> DDGLinksJson { get; set; }
    }

    public class Formlinks
    {
        [JsonProperty(PropertyName = "SiteId")]
        public int SiteId { get; set; }

        [JsonProperty(PropertyName = "FormId")]
        public int FormId { get; set; }

        [JsonProperty(PropertyName = "Url")]
        public string Url { get; set; }
    }

    public class Campaign
    {
        public int Id { get; set; }
        public string Name { get; set; }
        [JsonProperty(PropertyName = "startTs")]
        public DateTime StartDate { get; set; }
        [JsonProperty(PropertyName = "endTs")]
        public DateTime EndDate { get; set; }
        public Statistics Statistics { get; set; }
    }
    public class Statistics
    {
        public int TotalLeads { get; set; }
        public int ValidLeads { get; set; }
        public int InvalidLeads { get; set; }       
    }

    public class HydraResponse<T>
    {       
        [JsonProperty(PropertyName = "hydra:totalItems")]
        public int TotalItems { get; set; }
        [JsonProperty(PropertyName = "hydra:member")]
        public List<T> Member { get; set; }
    }
}
