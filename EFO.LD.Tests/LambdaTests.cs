
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Tests
{
    public class LambdaTests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Test1()
        {
         
            //var client = new AmazonLambdaClient("AKIAS7BTOPVM4UXOY5WN", "r+HMhwWQLQNKOXzvlhEI6VUj3j4rG24/vh1mGWwx", Amazon.RegionEndpoint.USEast2);

            //var functions = client.ListFunctionsAsync(new Amazon.Lambda.Model.ListFunctionsRequest
            //{
            //    MaxItems = 50
                 
            //}).GetAwaiter().GetResult();   
            
            //var mainFunctions = functions.Functions.Where(f => f.FunctionName.StartsWith("develop-contenthub-")).ToList();

            //mainFunctions.AddRange(functions.Functions.Where(f => f.FunctionName.StartsWith("develop-efo-")));


            //var functionNames = mainFunctions.Select(f => f.FunctionName).ToList();

            //var lambdaFunc = client.ListVersionsByFunctionAsync(new ListVersionsByFunctionRequest
            //{
            //    FunctionName = "develop-contenthub-CHScriptWhitePaperDistributorWo-8DMEdTd7Hux6"
            //}).GetAwaiter().GetResult();

            //// lambdaFunc.Versions.

            //var deletedVersionCount = 0;

            //foreach (var version in lambdaFunc.Versions)
            //{
            //    try
            //    {
            //        if (version.Version != "$LATEST")
            //        {
            //            Console.WriteLine($"Deleting version {version.Version}");
            //            var response = client.DeleteFunctionAsync(new DeleteFunctionRequest
            //            {
            //                FunctionName = "develop-contenthub-CHScriptWhitePaperDistributorWo-8DMEdTd7Hux6",
            //                Qualifier = version.Version
            //            }).GetAwaiter().GetResult();
            //            deletedVersionCount++;
            //        }
            //    }
            //    catch (Amazon.Lambda.Model.ResourceConflictException ex)
            //    {
            //        continue;
            //    }
               
            //}



            //var a = 1;

            //    (new AddLayerVersionPermissionRequest
            //{
            //    Action = "lambda:GetLayerVersion",
            //    LayerName = "my-layer",
            //    Principal = "223456789012",
            //    StatementId = "xaccount",
            //    VersionNumber = 1
            //});

            //string revisionId = response.RevisionId;
            //string statement = response.Statement;
        }
    }
}
