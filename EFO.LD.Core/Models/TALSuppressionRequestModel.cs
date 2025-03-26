using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFO.LD.Core.Enums;
using EFO.LD.Core.Models.Base;

namespace EFO.LD.Core.Models
{
    public class TALSuppressionRequestModel
    {
        public string Id { get; set; }
        public TALSuppressionFileTypeEnum FileType { get; set; }
    }

    public class TALFileUploadRequestModel
    {
        public string Id { get; set; }
        public TALSuppressionFileTypeEnum FileType { get; set; }
        public string FileName { get; set; }
        public string FileContent { get; set; }
        public string SuppressionFieldName { get; set; }
        public string DomainFieldName { get; set; }
    }
}
