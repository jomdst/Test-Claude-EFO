using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Utils
{
    public class FileHelper
    {
        public static byte[] GetFileByteArray(string url, out string fileName)
        {
            MemoryStream destination = new MemoryStream();
            fileName = Guid.NewGuid().ToString("N");

            using (HttpClient client = new HttpClient())
            {
                using (HttpResponseMessage response = client.GetAsync(url).GetAwaiter().GetResult())
                {
                    var contentType = response.Content.Headers.ContentType;

                    fileName += !string.IsNullOrEmpty(contentType.MediaType) ? "." + contentType.MediaType.Split('/')[1] : string.Empty;

                    using (Stream streamToReadFrom = response.Content.ReadAsStreamAsync().GetAwaiter().GetResult())
                    {
                        streamToReadFrom.CopyTo(destination);
                    }
                }
            }

            return destination.ToArray();
        }
    }
}
