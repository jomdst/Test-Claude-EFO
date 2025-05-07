using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class FileUploadRequestModel
    {
        public string BucketName { get; set; }
        public string FolderDirectory { get; set; }
        public IFormFile File { get; set; }
    }
}
