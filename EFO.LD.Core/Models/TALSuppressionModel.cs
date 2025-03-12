using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Amazon.DynamoDBv2.DataModel;

namespace EFO.LD.Core.Models
{
    public class TALSuppressionModel
    {
        public string PK { get; set; }
        public string SK { get; set; }
        public string Id { get; set; }
        public string TenantId { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
        public string TALFileName { get; set; }
        public bool IsTALFileUploaded { get; set; }
        public string SuppressionFileName { get; set; }
        public bool IsSuppressionFileUploaded { get; set; }
        public string SuppressionFieldName { get; set; }
        public string DomainFieldName { get; set; }
        public string ErrorsJson { get; set; }
        public string Checksum { get; set; }
        public int? Version { get; set; }
        public int CurrentVersion { get; set; }
        public DateTime CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
    }
}
