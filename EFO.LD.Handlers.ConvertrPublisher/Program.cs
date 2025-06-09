using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.SQSEvents;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Adestra;
using EFO.LD.Core.Models.ReprocessLeads;
using EFO.LD.Core.Settings;
using EFO.LD.Repositories.EntityFramework.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Handlers.ConvertrPublisher
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "DEVELOP");
                Environment.SetEnvironmentVariable("EfoSettings__EfoSubmissionTable", "develop-efo-EfoSubmissionTable-89KUH4J0IUB2");
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVM4DSJQD7E");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "7a2ZSYRYWWENC2aSbLY6gc5qXCcjYf+AoNMP5ZUj");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEMf//////////wEaCXVzLWVhc3QtMiJGMEQCIC7U9pKP8KHT4uM4y+2ugYdQQlY6q4CJKaYLoo+98ekGAiBz8AWk/ywIQVa9TTn1SbClIPnRev3S9SsqeYdVFM+hCSqiAwig//////////8BEAAaDDIwNDExODg1MDkwNSIMbV/d8umKCSAoW30sKvYCtICh9iML3Yoi4DgAZefJQyvAXDzpowRkvS75kUKnTFkF/r/ZOA6fGV1Jll30MBQ7xj5y5CQhAZzofZhE0ElDZJMSnw8crUVAlJLaNyF/kcp27Jt5P1QmA+xE8BLkZ9cSS2dIwNZEisdshqdpNvGzMucMihK3ud7Thi4ZgHf2ymJ80z47Bw3qhX47vjqhkSfvpS7mcTp4szdMInOT0YXAxCrqACFmtQw9K4tMYPG7d7qtr5uNwdaVIjdzD7mzA29ws5tRxB3WjMl9TWgmSNcZfrD3rkcMlpSrqeT34xgp9IU6F9ePpzqAOzIGz/hoU9mmoy6IUOhGPgHzYwbjlh57f4ZOl91pm6BVD6qVav/86mF1LIanDkBNG97+zPAyKhYpBNks6MI7N+KEUUiYUogiCUg4zQ69B0ybXIXpIUVX4GADLJAInUr8PTFfTVTEz4oI+9y1b9IAe87KFR2jytku7679w/vm4AMxn8XcPkzHLaHS72OzJncw1o2awgY6pwEzPAaM3YzM52IQxgse3B1TJtw859Is4V7wf05VDPK8/XDrWOJTCrlLyYKe7PTZtburYZBXqx5xJHx4ZT/b8x3TiQUFuJQ9aimnhZDFSH/xJDdFAX844aRjwNGxOKDUqEYsco7iUT/m2HJytGOHWHOqjsT2p3ER7z7yFd+HYYCASKC5/WQgcrRRkudniNC1B2ynMSm8p2X+Sj9z1eiRmRUHBcxtf91rIQ==");

                var convertrSettings = new ConvertrSettings()
                { 
                    BaseApiUrl = "https://dev.cvtr.io",
                    Username = "develop-jerome.corpuz@demandscience.com",
                    Password = "Jac-84cvtr",
                    PublisherUsername = "publisher@demandscience.com",
                    PublisherPassword = "2#aiE8sA,)39Afs@"
                };

                var secret = JsonConvert.SerializeObject(convertrSettings);

                var func = new Function();
                var evnt = new SQSEvent();

                evnt.Records = new List<SQSMessage>();
                evnt.Records.Add(new SQSMessage
                {
                    MessageId = "aa619a2b-c091-4caa-90ff-ec43129b9d6a",
                    Body = "{\"CampaignId\":71203,\"FormId\":14182,\"UploadedToConvertr\":\"false\",\"FileName\":\"71203_14182_20250101-20250605_06042025_3.csv\",\"DateFrom\":null,\"DateTo\":null}"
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
