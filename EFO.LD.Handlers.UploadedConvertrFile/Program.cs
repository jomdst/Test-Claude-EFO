using Amazon.Lambda.SQSEvents;
using Amazon.Runtime.Internal.Transform;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Handlers.UploadedConvertrFile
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
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVM5FHVA443");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "ySrDICiC45Ij5UKOPQ7Oa0K83b9WZ+Pjz+CiWpd9");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEP7//////////wEaCXVzLWVhc3QtMiJFMEMCIB/bYT8K6yS+dVwCEbDiNeDjDQR3gk11FCCBqjL3s/FmAh8Qbe4fwWVh9vQMuiBtBQi/TT86lb5rWl38C8SVgKCnKqIDCNf//////////wEQABoMMjA0MTE4ODUwOTA1IgwnTvyEQ88F7fPzTisq9gIWoSp+RrI3I98S86mntdIdrld2FZSCE2SyhP1srekAKtH9RgRLj95F4vaDvKULqFMuaNLsynTgbg5sQUgs+ZyS2Ur52U/b3E4h+A+euwbQ+YRcs+WoB9Rr9zfEr68HxX3bi8bMg9wDE/tDaTeLlJ4zPiviWLTuuMp1P5UUXOZZvShpJNO11VMCDPpJjUW+eTmPZidkrQN83qzPO7NgetkSsZex/DAlSnDBifKmCQ8rdJk+jQSP8xSamomaaEGGwFFuxQV3xMPvZm7e08JbnOni7TyEAIq8rpkSGK4e/BRLQvx7tZaLxIQi/7skMefhIj/E+6v8zH1LTkpewbj6h8E6LEFJJPFEgn97fvMcbPlFb4NY8lnUWxhUBn9/jCHH64gez6/xTsZIBqp1mnEKWTgDH4vHo9n/fhbR5DdatjvcdA7Z3i5DbLJSXdkH6y8IZZHxhvY1ERYlYq+Bwo9dSIZyUTZK821PzU9ASrTsmg5z3z2a688yDjDelqbCBjqoAVdd6VJfszP9LwnV8qvxEPG0hIOA/xB3pVYzzsHNA6YGS4kJok11c+2gpJ2fh/yV/Krweoipczt/sAGgpWQyuQn4MLXYgU4W5r7rUuyQyVwkdbUoVGETFfJHHp4jkLSqCqG48XeR00MWO4KI3X2E4wR224/EOjXk7NyX5Jd94VH26WnfhAwaXQiMlJzh2VUAlgTffISAy56hrufH3Yn13fQNjX4Bj7A3TQ==");
                
                Environment.SetEnvironmentVariable("LeadFileSettings__AccessKey", "ASIAS7BTOPVM5FHVA443");
                Environment.SetEnvironmentVariable("LeadFileSettings__SecretKey", "ySrDICiC45Ij5UKOPQ7Oa0K83b9WZ+Pjz+CiWpd9");
                Environment.SetEnvironmentVariable("LeadFileSettings__SessionToken", "IQoJb3JpZ2luX2VjEP7//////////wEaCXVzLWVhc3QtMiJFMEMCIB/bYT8K6yS+dVwCEbDiNeDjDQR3gk11FCCBqjL3s/FmAh8Qbe4fwWVh9vQMuiBtBQi/TT86lb5rWl38C8SVgKCnKqIDCNf//////////wEQABoMMjA0MTE4ODUwOTA1IgwnTvyEQ88F7fPzTisq9gIWoSp+RrI3I98S86mntdIdrld2FZSCE2SyhP1srekAKtH9RgRLj95F4vaDvKULqFMuaNLsynTgbg5sQUgs+ZyS2Ur52U/b3E4h+A+euwbQ+YRcs+WoB9Rr9zfEr68HxX3bi8bMg9wDE/tDaTeLlJ4zPiviWLTuuMp1P5UUXOZZvShpJNO11VMCDPpJjUW+eTmPZidkrQN83qzPO7NgetkSsZex/DAlSnDBifKmCQ8rdJk+jQSP8xSamomaaEGGwFFuxQV3xMPvZm7e08JbnOni7TyEAIq8rpkSGK4e/BRLQvx7tZaLxIQi/7skMefhIj/E+6v8zH1LTkpewbj6h8E6LEFJJPFEgn97fvMcbPlFb4NY8lnUWxhUBn9/jCHH64gez6/xTsZIBqp1mnEKWTgDH4vHo9n/fhbR5DdatjvcdA7Z3i5DbLJSXdkH6y8IZZHxhvY1ERYlYq+Bwo9dSIZyUTZK821PzU9ASrTsmg5z3z2a688yDjDelqbCBjqoAVdd6VJfszP9LwnV8qvxEPG0hIOA/xB3pVYzzsHNA6YGS4kJok11c+2gpJ2fh/yV/Krweoipczt/sAGgpWQyuQn4MLXYgU4W5r7rUuyQyVwkdbUoVGETFfJHHp4jkLSqCqG48XeR00MWO4KI3X2E4wR224/EOjXk7NyX5Jd94VH26WnfhAwaXQiMlJzh2VUAlgTffISAy56hrufH3Yn13fQNjX4Bj7A3TQ==");

                Environment.SetEnvironmentVariable("S3Settings__AWSAccessKey", "ASIAS7BTOPVM5FHVA443");
                Environment.SetEnvironmentVariable("S3Settings__AWSSecretKey", "ySrDICiC45Ij5UKOPQ7Oa0K83b9WZ+Pjz+CiWpd9");
                Environment.SetEnvironmentVariable("S3Settings__AWSSessionToken", "IQoJb3JpZ2luX2VjEP7//////////wEaCXVzLWVhc3QtMiJFMEMCIB/bYT8K6yS+dVwCEbDiNeDjDQR3gk11FCCBqjL3s/FmAh8Qbe4fwWVh9vQMuiBtBQi/TT86lb5rWl38C8SVgKCnKqIDCNf//////////wEQABoMMjA0MTE4ODUwOTA1IgwnTvyEQ88F7fPzTisq9gIWoSp+RrI3I98S86mntdIdrld2FZSCE2SyhP1srekAKtH9RgRLj95F4vaDvKULqFMuaNLsynTgbg5sQUgs+ZyS2Ur52U/b3E4h+A+euwbQ+YRcs+WoB9Rr9zfEr68HxX3bi8bMg9wDE/tDaTeLlJ4zPiviWLTuuMp1P5UUXOZZvShpJNO11VMCDPpJjUW+eTmPZidkrQN83qzPO7NgetkSsZex/DAlSnDBifKmCQ8rdJk+jQSP8xSamomaaEGGwFFuxQV3xMPvZm7e08JbnOni7TyEAIq8rpkSGK4e/BRLQvx7tZaLxIQi/7skMefhIj/E+6v8zH1LTkpewbj6h8E6LEFJJPFEgn97fvMcbPlFb4NY8lnUWxhUBn9/jCHH64gez6/xTsZIBqp1mnEKWTgDH4vHo9n/fhbR5DdatjvcdA7Z3i5DbLJSXdkH6y8IZZHxhvY1ERYlYq+Bwo9dSIZyUTZK821PzU9ASrTsmg5z3z2a688yDjDelqbCBjqoAVdd6VJfszP9LwnV8qvxEPG0hIOA/xB3pVYzzsHNA6YGS4kJok11c+2gpJ2fh/yV/Krweoipczt/sAGgpWQyuQn4MLXYgU4W5r7rUuyQyVwkdbUoVGETFfJHHp4jkLSqCqG48XeR00MWO4KI3X2E4wR224/EOjXk7NyX5Jd94VH26WnfhAwaXQiMlJzh2VUAlgTffISAy56hrufH3Yn13fQNjX4Bj7A3TQ==");


                var func = new Function();
                var evnt = new SQSEvent();

                evnt.Records = new List<SQSMessage>();
                evnt.Records.Add(new SQSMessage
                {
                    MessageId = "976fad69-3c2a-4733-8f31-173fa23cd35b",
                    Body = "{\"UploadedFileId\":8,\"RecordStatus\":2}"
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
