using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Handlers.LeadsListHeaderDistributor
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "DEVELOP");
                Environment.SetEnvironmentVariable("EfoSettings__ProcessLeadsListQueueUrl", "");
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVM3BIYBCTY");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "sjbG48AdFkiRhvNPRjSfAk47F6XLuBhyj/rf+T5i");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEFgaCXVzLWVhc3QtMiJHMEUCIQDLXYVitmIzf491cYbfYFKcUXuxiLtB/RqMf2WhVMKQJgIgHgR4E0FSQYWZENu49DnoWrJIlmocd5I+G4Y/3g66eAQqmQMIERAAGgwyMDQxMTg4NTA5MDUiDC50S/4xJLxLQpESYCr2AqRKswkGDx04+lRpymVxyJljeIPpF0DvQ0+nmIStIKYEEIoIEpIGFtkwVpo0bKZedz5iE8elqFAZTq64JPMclP5tnahxyqf68hq96sl+Yn5XdMT4KBWWA4ORoyqL2JzaVgOaN3+SQaSJmWDn0PDiNfBSKON8Q8U+myo0/pvQV4IBHqF35kGX3SQQm+dRS2sCndHK3lcQpSYubv4gvjZE9vMcfmeqCmw5my8SHd/apD+8zrADQSV5dEwhoetcAEK21YaNrEx2Sbom0rYjy2wz8zHKKZCSMaWzREPXaEy2OHtGyj6Jn+HKpZD4qAV13rc7A2D4tS+U8+Varq1p/xJH1gJjLg3V/vHU3bmQWXbe51QIMpXFluci4VyVfEku1NY06VyqhJfAdAyTcY4p2LZEUeiBoFh6AUvRrsXwSRMZ/4OKbphxZrkIpXrRt5PC5yAl4CL53ua3utOTXdv+9cBp1mv/T9JW48PGg4BLdre4URIwstxBxhrDMPOYkcEGOqYBlSL7Z2AYoH2kz6EKjKmCzV4NNRXpmtsL6a1XNIhTtDncP5RRihpy+CCFj2uJHtrHniGSP5TcLiYjuX1w3rq9uq2kWWkrQ5CrIo1jqi7ulGsPjFT1CwUxRA3HX7pBcgGLM+2tFsR5ad0/QA1K6A6+ggIZXnjePprX3fjkHjjsKIEDcoD1e+cqGaHMMR28DLO7oksKeQnwK7NRPk0hxbcgCB0pefy57A==");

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
