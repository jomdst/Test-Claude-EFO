using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.ConvertrPublisher
{
    public class ConvertrErrorListResponseModel
    {
        public IEnumerable<ConvertrErrorResponseModel> ConvertrErrors { get; set; }
    }

    public class ConvertrErrorResponseModel
    {

        [JsonProperty("fieldName")]
        public string FieldName { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("availableValues")]
        public string? AvailableValues { get; set; }

    }
}
