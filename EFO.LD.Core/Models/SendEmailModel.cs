using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class SendEmailModel
    {
        public SendEmailModel() { }
        public string Subject { get; set; }
        public string From { get; set; }
        public IEnumerable<string> To { get; set; }
        public IEnumerable<string> Cc { get; set; }
        public IEnumerable<string> Bcc { get; set; }
        public JsonElement Model { get; set; }
        public dynamic XModel { get; set; }
        public string S3TemplateFile { get; set; }
        public string ShortBody { get; set; }
        public bool IsBodyHTML { get; set; }
        public string Tag { get; set; }
        public IEnumerable<SendEmailAttachmentModel> Attachments { get; set; }
    }

    public class SendEmailAttachmentModel
    {
        public string S3RefAttachment { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
    }
}
