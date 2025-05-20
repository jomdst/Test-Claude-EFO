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
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVMXWA4VFEC");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "pzKri/QfOOSEFqTuOXo1ye0Q6N+HmCnbEj0C0o7B");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEOr//////////wEaCXVzLWVhc3QtMiJIMEYCIQDAg6WKi0HpSL+j5psnULGgN0ZDj9rKz3xrg+XO7pl+zAIhAMJDJU8XaPXridfoJsQMSSNb1KcpAEhjiQflFXdpXnjBKqIDCKP//////////wEQABoMMjA0MTE4ODUwOTA1IgxkUg58l6nPVJVv8hAq9gKvcA+qJaFSpo5ZF4VpysL49qoJUyxJgWnmK+tC6OOPUYsQ84ldMGTg2lyyLNdRgR6skW1jrwSPM6QRNmLb+ZbzbQMtFQBqn0RHLhmGDrCE1pPVXhcAMv4KROjEt4z7eo6qFCT6tXTjFsawbU5wwkvaYDG+DU9Oj4I/6J/9olXx1PFe9a+WM3UsWUo5pQ32RcWQ4mdov8uZh+XZ5Ys4klFtVZ+HahT/XVIv/IBMbYiRbMkWIoRBkD1E6Vh2d8Y+4ekbiZpfSSgtfU18wtvp5Pwg6TwFpwKum0EN+xaA9HzXhaCELlopNOh9/WNm11gSePU1kN8nr7blrRl8QI/0UxP4G/4lBSqEgQ/uKS5KHlZc4+JFSMpMHbcWOQbbU+WaliKbUJRa+zcAOQKF7yvBALUfvq6Y1BQez7njfgzKrhRw2HTxK2s43lK3bNqITjpswYuEFYpelvVmLstDI7vUTquugLKUVdMCc5wpaBAlln7SK58SGUx39TCFnbHBBjqlAUx9DsA14G7RhielJRcQG1OfAW47pkThBq+R9YEiE+cOK+YzrmaMHquvYFNAqahTNtX6xqNgJk/c9/DexCxnR7rFiKKvBCyfJN5iiy0b94gf7cvI+/rnbZfHCFMfNKCVdUQUPKLvsTb4oENYDt+g9/IQPVanoyLpQzCT4GwZ16JPw5SdJX3FmlXRq6d9D0IPQrhtvmUyKvGkcIg2wGqy8TRMyy8rNw==");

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
