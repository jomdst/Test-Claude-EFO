using EFO.LD.Core.Utils;
using Polly;
using Polly.Retry;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFO.LD.Core.Extensions
{
    public class ResiliencyConstants
    {
        public const int RetryCount = 9;
        public const int RetryIntervalInMilliseconds = 1000;
        public const int ExponentialBackoff = 2;
        public const int DBRetryCount = 9;
        public const int DBRetryDelay = 30;
    }

    public static class ResiliencyExtensions
    {
        public static RetryPolicy WithRetryPolicy(this PolicyBuilder builder,
          int resiliencyRetryCount = ResiliencyConstants.RetryCount,
          int resiliencyIntervalInMilliseconds = ResiliencyConstants.RetryIntervalInMilliseconds,
          int resiliencyExponentialBackOff = ResiliencyConstants.ExponentialBackoff
          )
        {
            return builder.WaitAndRetry(
                                   resiliencyRetryCount,
                                   retryAttempt => TimeSpan.FromMilliseconds(resiliencyIntervalInMilliseconds * Math.Pow(resiliencyExponentialBackOff, retryAttempt)),
                                   (exception, timespan, retryCount, context) => {
                                       //int httpCode = -1;
                                       //var rex = (exception as RestResiliencyException);
                                       //if (rex != null)
                                       //{
                                       //    httpCode = rex.HttpCode;
                                       //}
                                       var ex = (exception as RestException);
                                       Console.WriteLine($"Retrying - retry count:{retryCount}, statuscode: {ex.HttpCode}");
                                   });
        }

        public static TResult InvokeResiliently<TResult>(this Policy policy, Func<TResult> invokeAction)
        {
            var result = policy.Execute<TResult>(() => {
                return invokeAction();
            });
            return result;
        }
    }
}
