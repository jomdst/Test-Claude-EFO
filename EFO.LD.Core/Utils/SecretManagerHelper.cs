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

            //efoSettings = new EfoSettings();

            //efoSettings.AccessKey = "ASIAS7BTOPVM35YZZPLJ";
            //efoSettings.SecretKey = "tetpwOrY0fp5d9VlqLc9GsDE3rPb4cMkKN3D7dGf";
            //efoSettings.SessionToken = "IQoJb3JpZ2luX2VjEFoaCXVzLWVhc3QtMiJHMEUCIEFZ/+0EprHZcgRG7MM3ISW5qhUP/UPfbhubx0qKqj4MAiEAtj7ltrU4SJseXUJF97vYoFkHZmQgkyoHBHCS3RUt4wAqogMIw///////////ARAAGgwyMDQxMTg4NTA5MDUiDJh3FJ6fB2N7fxFwxyr2AhXgYyM/pSfikSKVIfeC7fz376wrmOuWKdOJpChOWfja4TjCeFu4UrWBp1V4mvDmuGtT+/IZCmz6OdQ8lIx7Axak/ob+MYBB1WivZHTw6eIZUqM+qv/hO2YwPriGIMMGwgGypS5oC7K57wL3FTymAQS/mb7i/lggayLDMjV/pjQdI3YU5/UEG+50T82CmDOyk3aW63EHCwHLXbZob/dQ/qbAIIbpn1/K60IO8i3z+9/t81EupHn+BBsy6l8atdVPKzXi7e1mH9gSQ37fQiCETxjdPNy4UO0mr6ZmZ4OZOMsM8GPft4UBfy9rx9DjvW05JTtTae8QlgZFfJDpnKiPTouz51Y8HSmjGXBActqTaUBpB8Kpxo9Z6S8WapJIR4QHnvZMpXw/jTEpO/z+TRUx2AmNAVtWMMzCOCaEPAb+Ga5S/IP2AM+i6mMeCvZf4A7GlpXRulNsJ/LIuo/nArB9Y1BbfSqA+vZh4Jm305R5Gb/F/CANIELCMP6w/MUGOqYBeuEh0i4laKbfwP0l0bCt9SIfkj6PgRBzNdmurRcu8L0PFApUo2ddCfiWLw4FTW7vaeGoHyDA40LxT7NxKcjKUHxXD1pbszo8PvYlsGOdxNjBNUh2/2cGgdgeh82rmoy7UpZns13fnAxF1FL/MNMlXsNscUeDmenZH/t1/BEEM69X6TFuWB4TPYdaGAKiOEbezzdIomvcLiSPdXxBmCPKunWfhKfGBw==";

#if DEBUG
            if (!string.IsNullOrWhiteSpace(efoSettings.AccessKey) && !string.IsNullOrWhiteSpace(efoSettings.SecretKey))
            {

                client = new AmazonSecretsManagerClient(efoSettings.AccessKey, efoSettings.SecretKey, efoSettings.SessionToken, RegionEndpoint.USEast2);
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

            //efoSettings = new EfoSettings();

            //efoSettings.AccessKey = "ASIAS7BTOPVM35YZZPLJ";
            //efoSettings.SecretKey = "tetpwOrY0fp5d9VlqLc9GsDE3rPb4cMkKN3D7dGf";
            //efoSettings.SessionToken = "IQoJb3JpZ2luX2VjEFoaCXVzLWVhc3QtMiJHMEUCIEFZ/+0EprHZcgRG7MM3ISW5qhUP/UPfbhubx0qKqj4MAiEAtj7ltrU4SJseXUJF97vYoFkHZmQgkyoHBHCS3RUt4wAqogMIw///////////ARAAGgwyMDQxMTg4NTA5MDUiDJh3FJ6fB2N7fxFwxyr2AhXgYyM/pSfikSKVIfeC7fz376wrmOuWKdOJpChOWfja4TjCeFu4UrWBp1V4mvDmuGtT+/IZCmz6OdQ8lIx7Axak/ob+MYBB1WivZHTw6eIZUqM+qv/hO2YwPriGIMMGwgGypS5oC7K57wL3FTymAQS/mb7i/lggayLDMjV/pjQdI3YU5/UEG+50T82CmDOyk3aW63EHCwHLXbZob/dQ/qbAIIbpn1/K60IO8i3z+9/t81EupHn+BBsy6l8atdVPKzXi7e1mH9gSQ37fQiCETxjdPNy4UO0mr6ZmZ4OZOMsM8GPft4UBfy9rx9DjvW05JTtTae8QlgZFfJDpnKiPTouz51Y8HSmjGXBActqTaUBpB8Kpxo9Z6S8WapJIR4QHnvZMpXw/jTEpO/z+TRUx2AmNAVtWMMzCOCaEPAb+Ga5S/IP2AM+i6mMeCvZf4A7GlpXRulNsJ/LIuo/nArB9Y1BbfSqA+vZh4Jm305R5Gb/F/CANIELCMP6w/MUGOqYBeuEh0i4laKbfwP0l0bCt9SIfkj6PgRBzNdmurRcu8L0PFApUo2ddCfiWLw4FTW7vaeGoHyDA40LxT7NxKcjKUHxXD1pbszo8PvYlsGOdxNjBNUh2/2cGgdgeh82rmoy7UpZns13fnAxF1FL/MNMlXsNscUeDmenZH/t1/BEEM69X6TFuWB4TPYdaGAKiOEbezzdIomvcLiSPdXxBmCPKunWfhKfGBw==";


#if DEBUG
            if (!string.IsNullOrWhiteSpace(efoSettings.AccessKey) && !string.IsNullOrWhiteSpace(efoSettings.SecretKey))
            {
                client = new AmazonSecretsManagerClient(efoSettings.AccessKey, efoSettings.SecretKey, efoSettings.SessionToken, RegionEndpoint.USEast2);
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
