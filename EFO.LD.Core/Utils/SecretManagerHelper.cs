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

        public static async Task<T> GetAwsSecret<T>(string secretName, EfoSettings efoSettings = null)
        {
            //string secretName = secretName;
            var awsRegion = RegionEndpoint.GetBySystemName(region);

            IAmazonSecretsManager client;

#if DEBUG
            if (!string.IsNullOrWhiteSpace(efoSettings.AccessKey) && !string.IsNullOrWhiteSpace(efoSettings.SecretKey))
            {

                client = new AmazonSecretsManagerClient(efoSettings.AccessKey, efoSettings.SecretKey, RegionEndpoint.USEast2);
            }
            else
            {
                client = new AmazonSecretsManagerClient(awsRegion);
            }
#else
          
            client = new AmazonSecretsManagerClient(awsRegion);
            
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

        public static async Task UpdateSecret(string secretName, string secretValue, EfoSettings efoSettings = null)
        {
            //string secretName = secretName;
            var awsRegion = RegionEndpoint.GetBySystemName(region);

            IAmazonSecretsManager client;

#if DEBUG
            if (!string.IsNullOrWhiteSpace(efoSettings.AccessKey) && !string.IsNullOrWhiteSpace(efoSettings.SecretKey))
            {
                client = new AmazonSecretsManagerClient(efoSettings.AccessKey, efoSettings.SecretKey, RegionEndpoint.USEast2);
            }
            else
            {
                client = new AmazonSecretsManagerClient(awsRegion);
            }
#else
          
            client = new AmazonSecretsManagerClient(awsRegion);
            
#endif

            var secretVersionRequest = new ListSecretVersionIdsRequest
            {
                IncludeDeprecated = false,
                SecretId = secretName
            };

            var versionList = await client.ListSecretVersionIdsAsync(secretVersionRequest);

            if (versionList != null && versionList.Versions.Any())
            {
                Console.WriteLine($"Get Secret[{secretName}] versions total : [{versionList.Versions.Count()}] ");

                var previousVersion = versionList.Versions.Where(w => w.VersionStages.FirstOrDefault() == "AWSPREVIOUS").FirstOrDefault();

                if (previousVersion != null)
                {
                    Console.WriteLine($"Get Secret[{secretName}] versions label: [{previousVersion.VersionStages.FirstOrDefault()}] ");

                    var removeVersionRequest = new UpdateSecretVersionStageRequest
                    {
                        RemoveFromVersionId = previousVersion.VersionId,
                        SecretId = secretName,
                        VersionStage = "AWSPREVIOUS"
                    };

                    var removeVersion = await client.UpdateSecretVersionStageAsync(removeVersionRequest);

                    if (removeVersion.HttpStatusCode == System.Net.HttpStatusCode.OK)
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
