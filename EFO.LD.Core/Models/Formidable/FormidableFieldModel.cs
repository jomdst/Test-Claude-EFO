using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.Formidable
{
    public class FormidableFieldModel
    {
        [JsonProperty(PropertyName = "id")]
        public int? Id { get; set; }

        [JsonProperty(PropertyName = "name")]
        public string Name { get; set; }

        [JsonProperty(PropertyName = "field_key")]
        public string FieldKey { get; set; }

        [JsonProperty(PropertyName = "type")]
        public string Type { get; set; }

        [JsonProperty(PropertyName = "default_value")]
        public string DefaultValue { get; set; }

        [JsonProperty(PropertyName = "field_order")]
        public int? FieldOrder { get; set; }

        [JsonProperty(PropertyName = "required")]
        public int? Required { get; set; }

        [JsonProperty(PropertyName = "form_id")]
        public int? FormdId { get; set; }
    }
}
