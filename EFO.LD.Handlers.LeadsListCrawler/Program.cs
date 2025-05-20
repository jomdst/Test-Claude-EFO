using Amazon.Lambda.SQSEvents;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Adestra;
using EFO.LD.Repositories.EntityFramework.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Handlers.LeadsListCrawler
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "DEVELOP");
                Environment.SetEnvironmentVariable("EfoSettings__ProcessLeadsListQueueUrl", "");
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVMYP4Z4SXU");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "mLL8QPCHQRHM4rxu8Fx7BTqgtNIKFDvleaJTD0EE");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEHcaCXVzLWVhc3QtMiJHMEUCIHaVHmyFlSnmDRdcSWWKVZHmgcZT+S9yi86crTNDcQFcAiEAmZ0eOkTSp/YVw+7JKR/piVeiRopubtfjZNrLtBSXvn4qmQMIMBAAGgwyMDQxMTg4NTA5MDUiDKRQ1fx2Qetmbb3YiSr2AtKMhfKTjsCXLWhOv0t/+qyx7TSbleCcI9X/Q8pKr1nlYsqralywhsQyy8efDi4cj0sIcx1ij+hgKfzN9y4/RAslEu0pjFiUqX99vn1wIo4KWwkDyCPwsDW8x0fBAkfCA8zBYD1KmKKkrFyUf36vcwFwMDgaOs7I97rxe8pzYUD4rfdu2vgSmC1f+qgxuE+4jfPc6Kar4wVT4OTySWN/65WYhKAH+IhTHM2gSUWFbzdV1VL5wutvbuEg7L/7ayV+EBsuL24URxIWSbzWY05Ic1f8vv3+wk2w+77WKb0kI1cnaGx5CRWsET3U0MIxdrMFBJhLkQQO6WooBQ6rjfpZrmYK4F60E82G+BSDgJLyL10PhHeU+ZH/MRSocj15ai9YHziIVDWFC7mH4Hy1FVh6HxdSj38HnDDkW9J38ITHwRdlGiTwKkqxim0XoprldEszAhNiN22m9uiPB/wOOwgW/55wSYDLKtx3BVvP0GFP4ZcSoaeGnfDaMJqGmMEGOqYBh3lpUWdYjlyVjr57qVRUDQpqQAfzvdqqpedJ60yOKNAhZQdkbzaw69hV+rGhFbD1YkGFDbbuEjcoj2F6cf4Vb2dseUdP5nANqiPdGLV9XGLRy8jRdgw3fLyYYmmisML8pr8JW2NZHvFk8j6ZnDrgOQ4f1qgHfeKlEAXQB1PCCrz+wvkYS0MdAddPlhrTr4OHGmlX3HzI5q3MUjraeCQsqLa7sTzz8w==");

                var func = new Function();
                func.FunctionHandler(null, null);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }
    }
}
