using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Handlers.AdestraLeadsListHeaderDistributor
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "DEVELOP");
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVMX6FG22QD");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "sBsIEjP5YTH8zknjbggp9TAZ3O3JRcMwPkMKSh3c");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEBoaCXVzLWVhc3QtMiJHMEUCIBuKmDWQWtpTNjRNgtmDDkqK/4IOSTU7JyvK5X61Z+nrAiEAi9h76Qxx//S2NuJ/rlBUZbAXLa0Fuad4usEHdLpX31wqogMI0///////////ARAAGgwyMDQxMTg4NTA5MDUiDBe6WbVuDHvv7Y9U5Cr2Ajn35bkoxjOuwllcJtT2yFdIKBWQ0jGJFlaeWXBaPb/kj4455b4lItw2hqX2HlSMvkpB5rIktKXZrmglzPv2RM4qW2fVngZmu5ucEl/HNXkKQ06qvjWIAox+v0ZvJyaZqtBCn83k9cXZzl4rb4ApN0lhvY016J6JREX8ryMS/+0h0lg8ntluLgyAE8WvHUvOtaEzY86xtUFpSWdj8Q1P6DNSjRcP+JkhNmMmgbIbG4Nc08UGG/PpZUH0jVmyZgZ1jZpiU91Q+04HRce/W7FH+wtQ0tUt+Ad0W5+/4s/Dxk2CyiKTraOGHwB6fbUXQw8EHtlNJntZeI57bONS1aFkRoBpL7lwpYPertk5/aS6fo8Bsqza+n76gNZFJOpvOEQC/LDX6tNnHBJID4gOR2Acfs7+QyuRELKSLCb2NY+cvh6lzyWZpIUqYCM5DYzeRKiacqMT4AdJPE8VJ5MfEuyNt4WIx5z9KDsv8gYGUJvzwctS09CrAm89MIHwu8EGOqYBxMBR4Aws+so/AsDb79rF1JG0fja2Jc7OQI4nju1uMmChAr+6cTreAjnfVclsHy6f6GHAerEvyRKSNjH4McHrj6n0Ml8acaaCuWWyN1WOapGnKyPlF7F/sMD92X+lECXbddoj7VP8yx8ZT+9Mrn5MleSL8VfaWW43TG/EUGNwHWCIABsPsVYgD7Nz1t6GYxfdCRoS+lo+67UNyrfhn/rHXk7QgWbezQ==");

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
