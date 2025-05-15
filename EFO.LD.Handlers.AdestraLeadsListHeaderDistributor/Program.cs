using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Handlers.AdestraLeadsListHeaderDistributor
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "DEVELOP");
                Environment.SetEnvironmentVariable("EfoSettings__ProcessLeadsListQueueUrl", "");
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVM4R7WWSYI");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "32XIBUCpq40+ZFV6fKyPU68Feto3O/QiI1+J5XgW");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEGoaCXVzLWVhc3QtMiJHMEUCICCQdbfLwER8K2nzqSGxyAtrSogCzSVdRYKRuhazsaJFAiEAwrecwUlYEnh/o3MgKDSgCRKIDAl0teIUgaQ71CM/+ewqmQMIIxAAGgwyMDQxMTg4NTA5MDUiDADWm8/XTnSZ03jlpCr2AtfJMp0Ww6MTsbTYurQvpdHy0gqofIZr93nhVeb1HBB6Red3h6tN1TPzZvLLc0yLzNDoBK/BrreaQQvO7BF/fbkKKntiuZEgs/5AASUQSAgOFFN1+0O+yMmw9DEvgq0wMN2JrBdl6IHEGArwB29e906NMQWKFrwJiB1/G3dh5VKQuokROhMr0zvJt6IPWPTjBQIMBzrQOVf2a7/ZjNvMoxNuJr2lQcz+4nZW9gRqbW8JOUrfVf13Zbsaeyi+EubY4khIAGHRO2+IsV3C2zafzKYfA3vwc7/NLQ444lcMyybwS+DiGUK+IG5saNZ2otZH3X2BpZk4xv4qHcaP9qdbc2wFus+lQl+D2WLoQl87mlYn94asDxrm1dzTZ88jpyUKVUjdY+pH5GQJIWuPneXN2+LWn61I5uPOl9MhwveG75zwjFeaJntXBlfdCVu4I6DhotQeCgMV4/sZuHQpN/jh9+TxN01xru2sa4zDDDGe5YZztzECCdnyMJKWlcEGOqYB+cvOWLjiJNHtpWiVMHlgO5uFi2L9xnKGPQs0V3j7AEPQNm5rfqfwK9ZVeVYWqX00+LLIKclPNBXwUOayTEwZYpe5oFRwgotdoPiRpQfqjTYi9DzLW2Vg1NBIsosfZoZYAJ7/gL8MHDeQJEIyuyA/dKjg/IVOjIt0wuwZqWU+Ceyd056dtXWXEmJ80OuwqI9fXfqDAR3CVf+QCrZgfwDZtnZWNhoaBA==");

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
