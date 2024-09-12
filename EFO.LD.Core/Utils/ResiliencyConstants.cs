namespace EFO.LD.Core.Utils
{
    public class ResiliencyConstants
    {
        public const int RetryCount = 2;
        public const int RetryIntervalInMilliseconds = 61000;
        public const int ExponentialBackoff = 2;
        public const int DBRetryCount = 2;
        public const int DBRetryDelay = 30;
    }
}
