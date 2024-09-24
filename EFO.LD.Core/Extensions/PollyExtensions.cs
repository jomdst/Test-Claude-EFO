using EFO.LD.Core.Utils;
using log4net;
using Polly;
using Polly.Retry;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFO.LD.Core.Extensions
{
    public static class PollyExtensions
    {
        public static RetryPolicy DefaultAPIPolicy(this PolicyBuilder builder,
            ILog logger,
            string source,
            int instanceId,
            int resiliencyRetryCount = ResiliencyConstants.RetryCount,
            int resiliencyIntervalInMilliseconds = ResiliencyConstants.RetryIntervalInMilliseconds,
            int resiliencyExponentialBackOff = ResiliencyConstants.ExponentialBackoff
            )
        {
            return builder.WaitAndRetry(
                                   resiliencyRetryCount,
                                   retryAttempt => TimeSpan.FromMilliseconds(resiliencyIntervalInMilliseconds * Math.Pow(resiliencyExponentialBackOff, retryAttempt)),
                                   (exception, timespan, retryCount, context) =>
                                   {
                                       int httpCode = -1;
                                       string content = string.Empty;
                                       var rex = (exception as RestException);
                                       if (rex != null)
                                       {
                                           httpCode = rex.HttpCode;
                                           content = rex.Content;
                                       }
                                       //logger.LogInfo(instanceId, source, $"Retrying - retry count:{retryCount}, httpCode: {httpCode}, httpContent: {content}");
                                       //logger.LogError(instanceId, source, exception);

                                       Console.WriteLine($"Retrying - retry count:{retryCount}, httpCode: {httpCode}, httpContent: {content}");

                                   });
        }
    }
}
