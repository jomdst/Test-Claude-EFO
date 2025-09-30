using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Http;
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

        public static byte[] FileMemoryStreamConverter(IFormFile file)
        {
            var fileByte = new byte[0];

            try
            {
                using (var ms = new MemoryStream())
                {
                    file.CopyTo(ms);
                    var fileData = Convert.ToBase64String(ms.ToArray());
                    fileByte = Convert.FromBase64String(fileData);
                }

                return fileByte;
            }
            catch(Exception ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
        }

        public static string GetCellValue(Cell cell, SharedStringTablePart sharedStringPart)
        {
            if (cell == null || cell.CellValue == null) return "";

            string value = cell.CellValue.InnerText;

            if (cell.DataType != null && cell.DataType.Value == CellValues.SharedString)
            {
                return sharedStringPart.SharedStringTable.ElementAt(int.Parse(value)).InnerText;
            }

            return value;
        }

    }
}
