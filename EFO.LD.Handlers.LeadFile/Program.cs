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
                Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "DEVELOP");
                Environment.SetEnvironmentVariable("EfoSettings__EfoSubmissionTable", "develop-efo-EfoSubmissionTable-89KUH4J0IUB2");
                Environment.SetEnvironmentVariable("EfoSettings__AdestraQueueUrl", "https://sqs.us-east-2.amazonaws.com/204118850905/develop-efo-AdestraSubmissionQueue-RbyGjbigb0Hy");
                Environment.SetEnvironmentVariable("EfoSettings__AdestraDLQUrl", "https://sqs.us-east-2.amazonaws.com/204118850905/develop-efo-AdestraSubmissionDLQ-I2SNfYtER5e4");
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVMSHFOVVOP");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "/t8SNl6yIo8zVr06VfWlN+JXsvJRrfjs9CeysDin");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEJf//////////wEaCXVzLWVhc3QtMiJHMEUCIHvIPAhjuaCXeRaEinwBjPwhMQEdtStot2xlkyCvJNzXAiEAieTeTbIthzWbaYWM5aPRs/b747S33GMZaeVjiDR14oMqmQMIMRAAGgwyMDQxMTg4NTA5MDUiDIhgyd9fEclXlwocXCr2AkvAtABJb5GAv8cOCuqjg4lFoVrgsdlRAFcunLjdp+0m+yRWAR+GKdinmTK+7xMkXw4oQQWELQwQRUUS2ORJo9konNikyCg9HVliSVQdc0s/e2LsyYvSyUngh1u6iMbrHQcAW+tBfm6ECzHh0ki6K5nhyHvi8FNTO3JjCMqJzxRsDmgeFaoRWpQnAPr/o9fDY2bigdu+cUriLTzK+KU+QDHyfH9BD58qANG3nCZ+9M3kePpv1nKxMtcGUaXoaQDN9uad6X+lhx0Gpnh5yqXPgxa1X0xw9Sb2/8BfqRyYpe1xAaRS1+SVPQoPziSD+WOzjYk4dEkyAqghEDIN8aB+KmYBIs+DfTYMYGifP0olKFQCxQEDcBFBTJ94mgmswGN34FHjY8P/MZKAvUa4O8b/vgVBAi1D0pVd80m6ZkQZi0i1lxMx4DFvqFNSRNxocUN6F2QYEH+r2qx8IAHb0/3byADSCXAH4wzaqjtW8/jOAPUOK02iLdMoMOTUrsAGOqYBXYS2SrALoGAzQnRsjQsccFsEr/eCnp86A3cyfLsVkYO5tRCbyZCuYa5EoX8HjQz0fhT+EqDk5FRtCwPGPIQl6UQp71LeDMpy5agtfOILmxjgwyL+32mAFiSNr8K6LS3IRHFIe5PzImBf+8RGOsMHpmz1WNEVUBMCZIARLokXdmLhFsrcANWvadz5LBgLjDHUHv11StBW0YMtemmWu3HemZdj6GISMA==");
                Environment.SetEnvironmentVariable("LeadFileSettings__AccessKey", "ASIAS7BTOPVMSHFOVVOP");
                Environment.SetEnvironmentVariable("LeadFileSettings__SecretKey", "/t8SNl6yIo8zVr06VfWlN+JXsvJRrfjs9CeysDin");
                Environment.SetEnvironmentVariable("LeadFileSettings__SessionToken", "IQoJb3JpZ2luX2VjEJf//////////wEaCXVzLWVhc3QtMiJHMEUCIHvIPAhjuaCXeRaEinwBjPwhMQEdtStot2xlkyCvJNzXAiEAieTeTbIthzWbaYWM5aPRs/b747S33GMZaeVjiDR14oMqmQMIMRAAGgwyMDQxMTg4NTA5MDUiDIhgyd9fEclXlwocXCr2AkvAtABJb5GAv8cOCuqjg4lFoVrgsdlRAFcunLjdp+0m+yRWAR+GKdinmTK+7xMkXw4oQQWELQwQRUUS2ORJo9konNikyCg9HVliSVQdc0s/e2LsyYvSyUngh1u6iMbrHQcAW+tBfm6ECzHh0ki6K5nhyHvi8FNTO3JjCMqJzxRsDmgeFaoRWpQnAPr/o9fDY2bigdu+cUriLTzK+KU+QDHyfH9BD58qANG3nCZ+9M3kePpv1nKxMtcGUaXoaQDN9uad6X+lhx0Gpnh5yqXPgxa1X0xw9Sb2/8BfqRyYpe1xAaRS1+SVPQoPziSD+WOzjYk4dEkyAqghEDIN8aB+KmYBIs+DfTYMYGifP0olKFQCxQEDcBFBTJ94mgmswGN34FHjY8P/MZKAvUa4O8b/vgVBAi1D0pVd80m6ZkQZi0i1lxMx4DFvqFNSRNxocUN6F2QYEH+r2qx8IAHb0/3byADSCXAH4wzaqjtW8/jOAPUOK02iLdMoMOTUrsAGOqYBXYS2SrALoGAzQnRsjQsccFsEr/eCnp86A3cyfLsVkYO5tRCbyZCuYa5EoX8HjQz0fhT+EqDk5FRtCwPGPIQl6UQp71LeDMpy5agtfOILmxjgwyL+32mAFiSNr8K6LS3IRHFIe5PzImBf+8RGOsMHpmz1WNEVUBMCZIARLokXdmLhFsrcANWvadz5LBgLjDHUHv11StBW0YMtemmWu3HemZdj6GISMA==");



                var func = new Function();
                var evnt = new SQSEvent();

                evnt.Records = new List<SQSMessage>();
                evnt.Records.Add(new SQSMessage
                {
                    MessageId = "976fad69-3c2a-4733-8f31-173fa23cd35b",
                    Body = "{\"Id\":\"95a1d655a8874a269292e803ad6d4064\",\"CampaignId\":71551,\"FormId\":13832,\"Filename\":\"71551_13832_20250101-20250426_04252025_1\",\"DateStart\":\"2025-01-01T00:00:00\",\"DateEnd\":\"2025-04-26T23:59:59\",\"Username\":\"ryan.juanir@demandscience.com\",\"FilterCriteria\":[],\"Pagination\":{\"IncludeTotal\":true,\"Skip\":0,\"Take\":25,\"LastPaginationToken\":null},\"Sort\":[]}"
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
