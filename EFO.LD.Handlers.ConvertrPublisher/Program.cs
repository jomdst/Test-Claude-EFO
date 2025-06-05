using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.SQSEvents;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Adestra;
using EFO.LD.Core.Models.ReprocessLeads;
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
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVM7IZPWBXF");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "cSZ42iTFban1wELEA14n/Zaa2Ta2VRlt/BnVSfmY");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEG4aCXVzLWVhc3QtMiJHMEUCID5Z2FhqC1jK4hrVsnrF6mAL7SCRYgSYJzzzYhju6sjNAiEAkf7hx6F2hsxfnAnheIuhtDAovmHwKKybHWhlBu/CyRsqmQMIRxAAGgwyMDQxMTg4NTA5MDUiDMGuSeWmIMGO/y5OBir2Ar0dpyA335NW67ojy6dfZpq6ZgeIzrjY09Y7Ouyk4+kMWMZ+Jo/rY2XBC1lhstCnMZszZkk/GzD+OY0TM46Yk1aEip9f2UyxPjuv/nVkHUMauDg/2vLCFm+OCVeOBqqkU51zL0toKvFYNYFGMa7BUVUvjgh1DQM5E0qiBqVyvWhbezciQQCvsTsfYv5vD44qnzSJeOgp2OWFP0yLTV3tq4goiNC5+6zchlmg2LLO1FSAKM/7b72bjapNQLDX5UPrPs4WLjT/By0a9wJGLT4FmMaESaUI48RaLE7iYohG23m9GkF2BAX8fL/CHp68FjRrDpkdhOLFTXCI1oey/bVooUEe4jFPLKqhxnWovQ5TWbZ1RoM81kCbQ7K/XbenxncD8qEeLIrIJcpJXSv1XyWL9Dsa+TuumV2mj722+Gqa1R1UXnDFctCjHwdvw5NVR8CMGZW+VuFHJNP+Y5ouWn7PBlGAqjjLZf6d9AsPIXBNxtSaNbShB6UxMPa6hsIGOqYBCFbt7r+ZL4p6k2NriAnKam9lVBylml/jotyb+10PsoD3cHYyNnI/arMoC+T0jQBonY+HbNjdyCn2ViWu4EdhvGkOhC36rnyeijfEacy+X7VcGM8aammaL2v327ZId57UtAG3kZNWj9eQ1khkxAQps7fM1h/XENmGX29nxLjE1aKYihEcXCRBACsmPYpSTL4LFq9F1okchvx+k1H5NsSbecdZxL+hbw==");

                var func = new Function();
                var evnt = new SQSEvent();

                evnt.Records = new List<SQSMessage>();
                evnt.Records.Add(new SQSMessage
                {
                    MessageId = "aa619a2b-c091-4caa-90ff-ec43129b9d6a",
                    Body = "{\"CampaignId\":72561,\"FormId\":14032,\"UploadedToConvertr\":\"false\",\"FileName\":\"72561_14032_20250101-20250605_06042025_3.csv\",\"DateFrom\":null,\"DateTo\":null}"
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
