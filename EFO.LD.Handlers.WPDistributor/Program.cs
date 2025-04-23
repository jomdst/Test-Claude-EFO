

namespace EFO.LD.Handlers.WPDistributor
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
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "");
                Environment.SetEnvironmentVariable("EfoSettings__EntryPayloadInSeconds", "900");
                //Environment.SetEnvironmentVariable("EfoSettings__STWordpressUrl", "https://softwaretrends.com/wp-json/");
                //Environment.SetEnvironmentVariable("EfoSettings__EGWordpressUrl", "https://theenterpriseguide.com/wp-json/");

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
