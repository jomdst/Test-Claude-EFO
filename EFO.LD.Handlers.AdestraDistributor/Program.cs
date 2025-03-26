using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Handlers.AdestraDistributor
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
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVMV5SFU653");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "L08krx6EHmQ8TDIYQ2gdP8SbKIXxIHEqKLVG0OQq");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjELr//////////wEaCXVzLWVhc3QtMiJHMEUCIQCLMLfbl3s82FoGmQzfURj+pBQFEKXsbj+XS8Pjpkh6qgIgFiTLS3EZ7uxVkLD/AqRZJT31s0+imqRx7Ltx1EYYV5cqmQMIIxAAGgwyMDQxMTg4NTA5MDUiDLVH+EVFgwhuV7X2aCr2ArmNpFoK7j1ubOfjiJFjhoPHtaR2xs9LbtyrDRdMVjTzR6JRh1TP3zzLYpSOtXtKEYCNtjgCfyXj3t5xxm7bFizcJ6Akl8D3rJ4c8Ql+VEm2o2lBk3j9bvJo1lhLwsiniNtrwC1mq2nISmGMrVzrcMmynRl9yISbXmHQan0lMYHpZhY7/sPUlymFQ+jPEZyRIZTGdhiwrkxYhFE/eV+gQlmBj30zf/IuG7X5Yu70wQAjXE1zoTJMw13tQ+A+2kGxvuZ0sNCzFhgP/xYk1JKJLnC53hgygPbj4WSSf6vCJ8jopZAbXvf9G6bTMZ+9TVbNOTXkzt6FOdFigpnH0mlqicGFxxE7uAjUJJUp2zbtX+CRkgxbERx8BMatC5Qih5uoNAYCz8mCxJmkw0mb1dD5B2wwB6kTSzsIoDVnz4cHpyuzymUUSlBiTqMGFtXv5HaYoJeCBTk6ekEdxNf9AWzdh+g20xJSuoe7E21ZMoDf9ByvX5VOR19eMITJjb8GOqYBJVtBKv0i34cH/0VvzKjdoumy4wyy6OqUrPMvLJsuFkKz0g3U5GYoQQHsqdSQ66tq89lT2KHtTVtThu2vPL8YbPRbWalja23JoOADs9LCKjLbLOitXS8I2fBMebdnWGMNzQhRwuF8wqm8mMQJMsMLUFAyg2HV0kHLlfgLrzYtuZR575WXSqfihRkCiGigjjYmdi3jNrBtRfSmVGgVseCgVt//5fhBDg==");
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
