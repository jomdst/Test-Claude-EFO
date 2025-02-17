using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.Formidable
{
    public class CreateFormFieldModel
    {
        [JsonProperty(PropertyName = "fields")]
        public IEnumerable<FormFieldModel> Fields { get; set; }
    }

    public class FormFieldModel
    {
        [JsonProperty(PropertyName = "name")]
        public string Name { get; set; }

        [JsonProperty(PropertyName = "field_key")]
        public string FieldKey { get; set; }

        [JsonProperty(PropertyName = "description")]
        public string Description { get; set; }

        [JsonProperty(PropertyName = "type")]
        public string Text { get; set; } 
    }
}
