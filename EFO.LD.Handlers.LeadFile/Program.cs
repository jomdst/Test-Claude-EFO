using Amazon.Lambda.SQSEvents;
using Amazon.Runtime.Internal.Transform;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Handlers.LeadFile
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string accessKey = "ASIAS7BTOPVM5BHNFTEJ";
                string secretKey = "BepgUafHW8i9d79K+eOtbYctQzPHLwxLM4lBlwk9";
                string sessionKey = "IQoJb3JpZ2luX2VjEC4aCXVzLWVhc3QtMiJIMEYCIQDXFkhVussbbUs/SfnZRphM3HHJPQPFHYTtcWNX1bw5fgIhAPARi0fO0VFrW307aBOqRDe95/mk6vlVMXuKkByEdx52KpkDCEcQABoMMjA0MTE4ODUwOTA1Igyqh2Y9vNiXtFFcCzsq9gLnJHn6fDEjmkpqVPYKsb2ygQeNVt+uJpTxpSwuvgzBDQd6df463+v15x0rjQfv90rXRc2RFF5XjQSUSMnrh0fJcmS9HPWOamiRc5S+Cm8z2ChjvF1s75crkGpNw1LcsnZ6N9X2kiY/H0Z3lD9e9s9AmUvXgaSIjwECkaAeGfRVw3kyP9BK6hmY5mPF098z4nBxwGmEBNuIS851ne5J+KY2ClGbgixAy79RI+l6QCOOlvci89qul1a5k15xMwF+CYdjWCut5GOK3pxF3ydV3iQ2Ze6KIAIIcwiBjPP/t3LAgKjM40T7BrlfjM/IBitS+8+NQLSh+VNA3SpmwFeF6zjCOarnhqEVk7n+VdkT1zlEHqn5DwnLHZjEasmNAG6lYirgLYPHYDKLAZTnX8jv0RbJwqrTiNUb9ulkSRzH+XwVMynF5+06yHVgeGbhRbBm0PkasZKACvSu0OXz+mm3jHwuohB/OaF2fAHbCUxWf2Iikm4NISIi4zD/tdnDBjqlAXzwY65VO9F62K4mQ+f24JHfmHRq/ETd+E2HQWJd3DFgt0Ol/NuhMXdKLQlaYVEW/YMs1l+R7xpx7ZBgF3IGNNmX2vWXnBRIlXPiiG79VyaB6uNJJqDfIdPWmuNKtefrqMjP5TRvniNnugv3s/dK1DNN13jyxYwuLH3U/5m8+RzklnJziRRQy5jftZwhbo9lSahAEWEmvxnoa9FuGbVc9wcoMZ9CLw==";

                Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "DEVELOP");
                Environment.SetEnvironmentVariable("EfoSettings__EfoSubmissionTable", "develop-efo-EfoSubmissionTable-89KUH4J0IUB2");
                Environment.SetEnvironmentVariable("EfoSettings__AdestraQueueUrl", "https://sqs.us-east-2.amazonaws.com/204118850905/develop-efo-AdestraSubmissionQueue-RbyGjbigb0Hy");
                Environment.SetEnvironmentVariable("EfoSettings__AdestraDLQUrl", "https://sqs.us-east-2.amazonaws.com/204118850905/develop-efo-AdestraSubmissionDLQ-I2SNfYtER5e4");
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", accessKey);
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", secretKey);
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", sessionKey);
                Environment.SetEnvironmentVariable("LeadFileSettings__AccessKey", accessKey);
                Environment.SetEnvironmentVariable("LeadFileSettings__SecretKey", secretKey);
                Environment.SetEnvironmentVariable("LeadFileSettings__SessionToken", sessionKey);


                var func = new Function();
                var evnt = new SQSEvent();

                evnt.Records = new List<SQSMessage>();
                evnt.Records.Add(new SQSMessage
                {
                    MessageId = "f12ae1da-7cb6-4dc3-8d62-113aa2a91675",
                    Body = "{\"Id\":\"daa5aa9c9c3b438790e6dc913a5bd7df\",\"CampaignId\":72370,\"FormId\":14718,\"Filename\":\"72780_15067_20250401-20250715_07152025_1\",\"DateStart\":\"2025-04-01T00:00:00\",\"DateEnd\":\"2025-07-15T23:59:59\",\"Username\":\"ryan.juanir@demandscience.com\",\"FilterCriteria\":[],\"Pagination\":{\"IncludeTotal\":true,\"Skip\":0,\"Take\":25,\"LastPaginationToken\":null},\"Sort\":[]}"
                });

                func.FunctionHandler(evnt, null);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }
    }
}
