using System;
using System.Collections.Generic;
using System.Text;

namespace EFO.LD.Core.Dto
{
    public class AuditLogDto
    {
        public string Email { get; set; }
        public string Payload { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
