using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Amazon.DynamoDBv2.DataModel;

namespace EFO.LD.Core.Models
{
    public class TALSuppressionProcessModel
    {
        public string Id { get; set; }
        public string TALFilePath { get; set; }
        public string RawTALFilePath { get; set; }
        public string SuppressionFilePath { get; set; }
        public string SuppressionFieldName { get; set; }
        public string DomainFieldName { get; set; }
    }
}
