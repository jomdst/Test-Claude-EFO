using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Handlers.AdestraSubmission
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "DEVELOP");
                Environment.SetEnvironmentVariable("EfoSettings__EfoSubmissionTable", "develop-efo-EfoSubmissionTable-89KUH4J0IUB2");
                Environment.SetEnvironmentVariable("EfoSettings__ProcessLeadQueueUrl", "https://sqs.us-east-2.amazonaws.com/204118850905/develop-efo-ProcessLeadQueue-jf49qggUCG03");
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVMQZBUDIEL");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "niZslfgG0e8PRaz8xxD7jVZeh8KUphQhTizo9aUI");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEHwaCXVzLWVhc3QtMiJGMEQCIEOheFU4Kw+VkzLjO8N5/j/Qpq42GERxDUOfPPgO+ko+AiAxQ7AvHBCx4wGpLYOR7UAbhrUlSpHa9rRCY75QUn1uOSqiAwjl//////////8BEAAaDDIwNDExODg1MDkwNSIMUOf20LLyIA0t8UvoKvYCSXx4tMNw7BBRvUIGM2ASZQ0vgnSv1AxPh/W4wWDqXDkBPl00RoJPlsqZD+DUqLINZolJ95Xqkp8GQfxtOgFBMxy3kkrnrGW2NZUmrFYpKpN7BNjWpHiTnsklGRagaL9UYvwU4RAZierXDbMF6NYXsWDwPCwLNjf5GlE7XUmIWzClw9zGbC2VEHG0H6bqXLYfn+9Le4g88Kp2D5pNy8xxli1o9m7ey1j+d1IAvLAEpoBccdcu3AkIw83i8qKCCjPNFKlIYI9osaiJRx/x/zkYC1T8QUVAyoKQ08txmjqL5XgjNDrhjhsPlQ9py1CzbvdQNFjosePGAOCMDu0BF7CCShPoK4GpcehELo+nAiFYlotgGdKQGa5ANH2eBqRWtCkRKGuJ/IXI9Rpd6pqzaMpqAa1/dl5s5RpsB02TrAh4Zi+MH+YWsKvBqb2E+pN76hZuzU7o+NFmZMkLFtBZivyAkMu9FCzgQN3kc5WjU9sIieBbSCYx+CUwoKfsuAY6pwE7yKGC2/s98tUMB2zrzedH6cvDJsLPICgzj2/TwOeFVt85fXzHyIioyVovYngxBVYNu5F0fHLdnqXq8vubsAXVn93v49IkqJG78+/z4qVYTjvp3rvC6SwPiUob9PYhAjiZgXmcBHYQdH0A+ySdaXRNhnOBts0qtT7rGYyHqbrn/qUZe0dgtpxBkr3SqZcI2rZV260ak04LUxkSEsR0a6faDgQDyru4fQ==");
                Environment.SetEnvironmentVariable("EfoSettings__EntryPayloadInSeconds", "86400");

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
