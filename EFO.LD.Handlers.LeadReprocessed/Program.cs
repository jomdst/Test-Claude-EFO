using Amazon.Lambda.S3Events;
using static Amazon.Lambda.S3Events.S3Event;

namespace EFO.LD.Handlers.LeadReprocessed
{
    class Program
    {
        static void Main(string[] args)
        {
            Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "DEVELOP");

            Environment.SetEnvironmentVariable("EfoSettings__AWSAccessKey", "ASIAS7BTOPVM4TJSIKEI");
            Environment.SetEnvironmentVariable("EfoSettings__AWSSecretKey", "GxejXd81d6TbJyJ4YpC5Ak45hktHbCjLWZMn3OiM");
            Environment.SetEnvironmentVariable("EfoSettings__AWSSessionToken", "IQoJb3JpZ2luX2VjEBsaCXVzLWVhc3QtMiJHMEUCIF6TW73ZW5FzIWgG8bapgd27LOks2nKL9VMaTBPOku+DAiEAw5zHMgVC1XCt8CyOCe8O/x687qEAjmFgKL/7ocH2GygqogMItP//////////ARAAGgwyMDQxMTg4NTA5MDUiDG6QBMtIa/TjXf1XXir2Ahrl7JjNu3C0JfAuX8u+P9d+6fVo7DxJwW7z11TNDvPtepNGjryyqIxrQ/NmcyfL+Kuq/ZqQWe2h4h5o475L6LT3krAWp+C4/nTtYVUm9fBs1saAAEyBvn7YvwiMnjK65l2DM3LamKB2ukqtAvsrOSrzD7/Zj7KkOhoobsZcpoihwSjZaqS1lvbrixXPT/rXNK69hGhL1s1W0YRUMW2IZb36hxk4oGBZ9aM0CAfY4ohopFWtDTQYTflKbuytqSfKdfSJiPuUg2fakNhZyxtDak2yM/mD3fl69MaUKdugzWMtkbEyjNuydo5FR9N1WvqHRODpz6cJqlAtbuAhskGzxqVltSyqbBv7WZQBArRauMiFaI1Jd22BgSBeh70qJJN2xBwKnuM7UPbSiXNhcSL16tbZIutuM1wsrVJGrzftg+/C94Ml2qAEzscMw4V7OXiqmd7QW5x5kyzdwGwTcp+pr+IZzj9XWTuufvKzwFRudPckcAxtnYXPMMPNy8AGOqYBIwo1hULYfaKp9RCjABB1tmXzdQHpQYH0NrqXvVrl/WtDASsfhHiJ0htqE6UK+9YgOhK6QTjKSHTurdhvboIW62XjOptgYFU+yPMBGsxYpYldHIPXvHcNp2CnPtyBkwI5cRgY1bvt7nsI6EOBiUcn13sRII7ouScePUPmW5S4VBxVBBYpoauKC1VHR0SIkTXUArgV9yCm9+BwvZyssWhRtnAyjfvY6w==");

            Environment.SetEnvironmentVariable("S3Settings__AWSAccessKey", "ASIAS7BTOPVM4TJSIKEI");
            Environment.SetEnvironmentVariable("S3Settings__AWSSecretKey", "GxejXd81d6TbJyJ4YpC5Ak45hktHbCjLWZMn3OiM");
            Environment.SetEnvironmentVariable("S3Settings__AWSSessionToken", "IQoJb3JpZ2luX2VjEBsaCXVzLWVhc3QtMiJHMEUCIF6TW73ZW5FzIWgG8bapgd27LOks2nKL9VMaTBPOku+DAiEAw5zHMgVC1XCt8CyOCe8O/x687qEAjmFgKL/7ocH2GygqogMItP//////////ARAAGgwyMDQxMTg4NTA5MDUiDG6QBMtIa/TjXf1XXir2Ahrl7JjNu3C0JfAuX8u+P9d+6fVo7DxJwW7z11TNDvPtepNGjryyqIxrQ/NmcyfL+Kuq/ZqQWe2h4h5o475L6LT3krAWp+C4/nTtYVUm9fBs1saAAEyBvn7YvwiMnjK65l2DM3LamKB2ukqtAvsrOSrzD7/Zj7KkOhoobsZcpoihwSjZaqS1lvbrixXPT/rXNK69hGhL1s1W0YRUMW2IZb36hxk4oGBZ9aM0CAfY4ohopFWtDTQYTflKbuytqSfKdfSJiPuUg2fakNhZyxtDak2yM/mD3fl69MaUKdugzWMtkbEyjNuydo5FR9N1WvqHRODpz6cJqlAtbuAhskGzxqVltSyqbBv7WZQBArRauMiFaI1Jd22BgSBeh70qJJN2xBwKnuM7UPbSiXNhcSL16tbZIutuM1wsrVJGrzftg+/C94Ml2qAEzscMw4V7OXiqmd7QW5x5kyzdwGwTcp+pr+IZzj9XWTuufvKzwFRudPckcAxtnYXPMMPNy8AGOqYBIwo1hULYfaKp9RCjABB1tmXzdQHpQYH0NrqXvVrl/WtDASsfhHiJ0htqE6UK+9YgOhK6QTjKSHTurdhvboIW62XjOptgYFU+yPMBGsxYpYldHIPXvHcNp2CnPtyBkwI5cRgY1bvt7nsI6EOBiUcn13sRII7ouScePUPmW5S4VBxVBBYpoauKC1VHR0SIkTXUArgV9yCm9+BwvZyssWhRtnAyjfvY6w==");

            try
            {

                var evnt = new S3Event();
                evnt.Records = new List<S3Event.S3EventNotificationRecord>();
                evnt.Records.Add(new S3EventNotificationRecord
                {
                    AwsRegion = "us-east-2",
                    EventName = "ObjectCreated:Put",
                    EventSource = "aws:s3",
                    EventTime = DateTime.Now,
                    EventVersion = "2.1",
                    RequestParameters = new RequestParametersEntity()
                    {
                        SourceIPAddress = "112.208.180.94"
                    },
                    ResponseElements = new ResponseElementsEntity()
                    {
                        XAmzId2 = "E4NmwyqtHadST/k5DJhfx2VqBQrSOBC1U4D+tA3nZ88w/SXFb3tbBKS0tQUSl8qIFLYoeP3R06sN82ymULIFOf03wrOU4Xdlap6iOXvQ5QM=",
                        XAmzRequestId = "C2WA7A91ZMBQFMSZ"
                    },
                    S3 = new S3Entity()
                    {
                        ConfigurationId = "33fe4cfd-97e6-4eb8-a1a4-898b101939b9",
                        Bucket = new S3BucketEntity()
                        {
                            Name = "develop-efo-lead-reprocessing-bucket",
                            Arn = "arn:aws:s3:::develop-contenthub-convertr-reports-bucket",
                            OwnerIdentity = new UserIdentityEntity()
                            {
                                PrincipalId = "A1QQVRVOR8Y8MG"
                            }
                        },
                        Object = new S3ObjectEntity()
                        {
                            Key = "test.xlsx",
                            Size = 563727,
                            ETag = "d5238c883c8daa3891e1b8feeaf7c449",
                            Sequencer = "006749DCEBE1CA5604"
                        },
                        S3SchemaVersion = "1.0"
                    }
                });

                var func = new Function();
                func.FunctionHandler(evnt, null);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }
    }
}