using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Handlers.WPSubmission
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "DEVELOP");
                Environment.SetEnvironmentVariable("EfoSettings__EfoSubmissionTable", "develop-efo-EfoSubmissionTable-89KUH4J0IUB2");
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVMTOP2WMRY");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "ye5kHqaLOgppUT5F3l+1jpzAj4bho1rgJzy0Lcl6");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjECoaCXVzLWVhc3QtMiJGMEQCIEQu37XiDLGqcBiO908zJREpS+vi8TiBA8sXroTVvkqoAiAsibLHMMhLK8QaC5YoXoMnQvA5RDFUd/ftXpeYTPD9iSqiAwiT//////////8BEAAaDDIwNDExODg1MDkwNSIMUjUIf3Ubglt4fOCPKvYCxY6+jY6BJ4O9tQkxm4+9ChEqXQRRy/JK40dV3IKyRLIdVLUJUelmG7G9LgraqHbfEo4nr8DXg9Sc5mAlEUa339wNVrbidPOB48OlwMx8ZuihPMx8jnuzYZm1u1UO466jatEVm8qe9ovfrSK1bPEBLR+tyOyQOTikb+OaChk18X7uDK5dK0N1/IvBTfY5lJwq4pYKSvGGHU2A3/2JkaOUcJx/LqaORZvX5ziT6g98m9ED7T5Rq0OvjX5loGcuRAR2tOskCqP5nWoZdlmHak02yOd32jE2upnnvcoWY5AjeFIkH7jIXg5ayGSNB7dDuEqKJkTa79N1AHJJPkkYJaw8K6nduVWkYiQPI7aszKGp1Z11mkfpbO9apJwuU9SKR4Aq96y8eh6Hn/scp/15MRKJbL00g0woU68HtbwohvEltxZ5OLqQKWq92xkWYsK5E+LGSIx9/ZWYp8tqV/0xw9CbxReOjkomAR+8OAPAI9em3JVpfyXpgWEwkKTauAY6pwGyR6i4Z+XFpycaVpKxsE6Hms4EB0tij0+77nb+2ZarmsHtzbf3kbDbXDYqN4Y98YVZt6huoSXzQH87Ney+k0PmG5QprDcMooN1SnuucG/XKCAYnW1WUW8rdIOJIZazHtOsszXDqj2q+PDS9seyS+G0G9UZURW5T+F8D0vY9ZYFmcqyXY/+Sw1WJwdjLF5sFQlwsXcV/RP80ZngrCAGl+ASWzN2GXd+iw==");
                Environment.SetEnvironmentVariable("EfoSettings__EntryPayloadInSeconds", "3600");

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
