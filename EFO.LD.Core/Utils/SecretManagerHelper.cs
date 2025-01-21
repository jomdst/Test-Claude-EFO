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
        static string accesskey = "";
        static string secretkey = "";
        static string sessiontoken = "";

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
