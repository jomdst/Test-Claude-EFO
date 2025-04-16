using Amazon;
using Amazon.DynamoDBv2;
using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;
using EFO.LD.Core.Models;
using EFO.LD.Core.Settings;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Utils
{
    public static class SecretManagerHelper
    {
        static string region = "us-east-2";
        static string accesskey = "ASIAS7BTOPVMQYHHTOSX";
        static string secretkey = "3YodkBfLIPvajythXrY0Zu56nDi7A8aYmMrp06Y4";
        static string sessiontoken = "IQoJb3JpZ2luX2VjELz//////////wEaCXVzLWVhc3QtMiJHMEUCIGUg0DgX0DPWWmkfuG4sppOunx9rLw4hzzApfeztN+x9AiEAuYITXkqfCKCg0ARxbGpw+TqnvShKcbPkpsiD0QyFG6UqmQMIRRAAGgwyMDQxMTg4NTA5MDUiDARFP0HmONyio0IF0Sr2AjrSZDBB1awuJuGf7Y/xv/+wWPjbWiiwbPgyeJ8Kg2H6Y6C01L1CPJ2oqmtb3oRAQOy95eACA+XUdjkAH3Y8bHKiMl2a5sYm+kOCFrp/02K1mvWblbjSvooTiV7Urw97I2yORohIN3A1U14R3P1najOuRkbYjpDYjm/6rCpMrq3uQyoyuSLgWzaoyA3LwwIGB1vx8tA1E1A60yJWmkXBOSafb7FBkVHmtxXBs/cVZqQigBqEvidFlt2tj7MWuRAgX1N5/5qQQ8Yv1vuWSCK/QzyTeAlC99Cb/6y+mX6vw6tcTji+481fTozMvz5GeOSiWrCsnW88m0nABSakYv3vgXmNcxUerMRz3Bz8GCjfBqYvdaAwJ4CvfxEtmgeaUMFfMOHHNSZ8nCF59YmprxfMFrAo0IniXB2fW3Rsu8jOAhIGVN8YfmVi+UyTG+PbK0GBk66Kuc1qBbqa/OgBICFGZxRy+CCqJfKeQARedd38UWfQNgqp9CIJMI++/r8GOqYBeyJTrHbegVMgpHEgUiTaOgSlaIeqHlE7IoEq3FUxzMYeL/TT8BcDZlf7BuG+RyXuce5GO8CdxxndGii18vD3og+xaAhcRS+nwDKe9LHiUTN/s0bZKGOJnWA34UX6Tau5LWO4RiJ++dWWOMoDL4PKf2PBAU9qWPAY4CotQ/tRokiDuoJ23l0k4R40kQZV2i7Anv5X7aB3FgipNnF+raoungvBhqT7Cw==";

        public static async Task<T> GetAwsSecret<T>(string secretName)
        {
            //string secretName = secretName;
            var awsRegion = RegionEndpoint.GetBySystemName(region);

            IAmazonSecretsManager client;

#if DEBUGX
            // 
#else
            if (!string.IsNullOrWhiteSpace(accesskey) && !string.IsNullOrWhiteSpace(secretkey))
            {

                client = new AmazonSecretsManagerClient(accesskey, secretkey, sessiontoken, awsRegion);
            }
            else
            {
                client = new AmazonSecretsManagerClient(awsRegion);
            }
#endif

            GetSecretValueRequest request = new GetSecretValueRequest
            {
                SecretId = secretName,
                VersionStage = "AWSCURRENT", // VersionStage defaults to AWSCURRENT if unspecified.
            };

            var response = await client.GetSecretValueAsync(request);
            var secret = response.SecretString;
            //var secret = "{\"convertr-cred\":{\"username\":\"user1\", \"password\":\"pass1\"}}";

            Console.WriteLine($"GetAwsSecret SecretName : {secretName}, Value:{secret}");
            var message = JsonConvert.DeserializeObject<T>(secret);
            return message;
        }

        public static async Task UpdateSecret(string secretName, string secretValue)
        {
            //string secretName = secretName;
            var awsRegion = RegionEndpoint.GetBySystemName(region);

            IAmazonSecretsManager client;

#if DEBUGX
            // 
#else
            if (!string.IsNullOrWhiteSpace(accesskey) && !string.IsNullOrWhiteSpace(secretkey))
            {

                client = new AmazonSecretsManagerClient(accesskey, secretkey, sessiontoken, awsRegion);
            }
            else
            {
                client = new AmazonSecretsManagerClient(awsRegion);
            }
#endif

            var secretVersionRequest = new ListSecretVersionIdsRequest
            {
                IncludeDeprecated = false,
                SecretId = secretName
            };

            var versionList = await client.ListSecretVersionIdsAsync(secretVersionRequest);

            if(versionList != null && versionList.Versions.Any())
            {
                Console.WriteLine($"Get Secret[{secretName}] versions total : [{versionList.Versions.Count()}] ");

                var previousVersion = versionList.Versions.Where(w => w.VersionStages.FirstOrDefault() == "AWSPREVIOUS").FirstOrDefault();

                if(previousVersion != null)
                {
                    Console.WriteLine($"Get Secret[{secretName}] versions label: [{previousVersion.VersionStages.FirstOrDefault()}] ");

                    var removeVersionRequest = new UpdateSecretVersionStageRequest
                    {
                        RemoveFromVersionId = previousVersion.VersionId,
                        SecretId = secretName,
                        VersionStage = "AWSPREVIOUS"
                    };

                    var removeVersion = await client.UpdateSecretVersionStageAsync(removeVersionRequest);

                    if(removeVersion.HttpStatusCode == System.Net.HttpStatusCode.OK)
                    {
                        Console.WriteLine($"Successfully Remove Secret[{secretName}] versions label: [{previousVersion.VersionStages.FirstOrDefault()}] ");
                    }
                }
            }

            UpdateSecretRequest request = new UpdateSecretRequest
            {
                SecretId = secretName,
                SecretString = secretValue
            };

            Console.WriteLine($"Updating Secret[{secretName}] with value [{secretValue}] ");

            await client.UpdateSecretAsync(request);

            Console.WriteLine($"Done secret update : {secretName}, Value:{secretValue}");
        }
    }
}
