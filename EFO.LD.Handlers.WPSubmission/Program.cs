using Amazon.Lambda.SQSEvents;
using EFO.LD.Core.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Amazon.Lambda.SQSEvents.SQSEvent;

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
                Environment.SetEnvironmentVariable("EfoSettings__ProcessLeadQueueUrl", "https://sqs.us-east-2.amazonaws.com/204118850905/develop-efo-ProcessLeadQueue-jf49qggUCG03");
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVMYVDTKK2H");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "gypD89LQFLQN/O/2PKf96lX3wnoF0RSJCHFldPK+");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjELn//////////wEaCXVzLWVhc3QtMiJHMEUCIQCJ0+pgxMSUrOndYG6DqzrmsbixcWo0tNFh9jEV6yMSWQIgTmNuu1RVKNpyafovMTwuTdVGWSWpnB2L3YUoiOPSCqEqmQMIQhAAGgwyMDQxMTg4NTA5MDUiDKin8veLoVhjnNasCSr2AprvOZc+6xMGYSfAKyYM9mL/XDRe682m2XO+7nEGwSL5BSTTXSGvxX7OeAhiL/r21LcuyKzwrscVGiksYiGo8L69hUIFL3kOer52MjrsAY9HJ2kboxe5NTNVTWXEBdJhe2WPAHr0R1RpTUI41zsObQv04m759QZYN8XEHs3u/DiedIq6Dba3XAUSkmiXlxbTV14F6B2XWAk0YYKAvyKNG4U/HCGSToQ7y1ojJFnyTjrhS0ytDV1VgVIwoyiNTN/hSLftaSjmG/HxbAWKFxb8S9b2FRfykez7ZzjuIhsYlcIJmhZmu+GKvV61dnCu1SqjPrMaTtOpbXLmJUPGesQn4myxP39NLkET7myLTc88HL/B8y0RsyaX1lGABKkZgMII7Br/gMBTlwkloRfiirdxi798erBbw8P9dUOZKPulbJJW2XhmCUNZlZqfRE6uWhdNEK3NSl2X8v8dUHo80FOVtGiQ7aBHkDNwtNW+myabrqYMOiERnDKeMP3Y/b8GOqYBGue3hBtdPn0I7ysnvJwQJ0KbspHOI/qiwy8oY+md8g6ULKH+DEykrCaDT79yA+U/wKUqBrm7uzSgvDnG/dUCfeFpPtSZ31aYKMwbF46wWQ3ZE40HPa1aF9gRbrJ3f+xneHHcZT7Ldk3NFXoy1hUNtkoqjUkGggpbTLDJBw8BjXfGkW18SqRLAnx1EJkvsgb6x5duKH0esA9uyvw9n3mOK7B3FTEIug==");
                Environment.SetEnvironmentVariable("EfoSettings__EntryPayloadInSeconds", "900");

                var func = new Function();
                var evnt = new SQSEvent();

                evnt.Records = new List<SQSMessage>();

                var payload = new EntryResultModel()
                {
                    Email = "rleonard@ltcr.com",
                    PublisherCreatedDate = DateTime.Now,
                    CampaignId = 72024,
                    FormId = 14032,
                    LinkUrl = "https://softwaretrends.com/whitepaper/hris-buyers-guide-4",
                    JsonResult = "{\"CampaignId\":72024,\"email\":\"rleonard@ltcr.com\",\"form_id\":14032,\"publisher_created_date__c\":\"2025-04-16T08:52:11.2360212Z\",\"asset_downloaded__c\":null,\"link_url\":\"https://softwaretrends.com/whitepaper/hris-buyers-guide-4\",\"JsonResult\":null}"

                };

                evnt.Records.Add(new SQSMessage
                {
                    MessageId = "aa619a2b-c091-4caa-90ff-ec43129b9d6a",
                    Body = JsonConvert.SerializeObject(payload)
                    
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
