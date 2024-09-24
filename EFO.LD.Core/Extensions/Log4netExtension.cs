using log4net;
using log4net.Config;
using Microsoft.AspNetCore.Builder;
using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;

namespace EFO.LD.Core.Extensions
{
    public static class Log4netExtension
    {
        static Random _random;

        static Log4netExtension()
        {
            _random = new Random(1717);
        }

        public static int GenerateInstanceId(this ILog log)
        {
            return _random.Next(
                100000000,
                999999999);
        }

        public static Stopwatch CreateAndStartStopWatch(this ILog log)
        {
            var stopWatch = new Stopwatch();
            stopWatch.Start();

            return stopWatch;
        }

        public static void LogPerformance(this ILog log, int instanceId, Stopwatch stopWatch, string source, int thresholdInSeconds)
        {
            stopWatch.Stop();

            if (stopWatch.Elapsed.TotalSeconds > thresholdInSeconds)
                log.Error($"{instanceId} {source} has elapsed in {stopWatch.Elapsed.TotalSeconds} secs and has exceeded the threshold");
            else
                log.Info($"{instanceId} {source} has elapsed in {stopWatch.Elapsed.TotalSeconds} secs");
        }


        public static void LogError(this ILog log, int instanceId, string source, Exception error)
        {
            log.Error($"{instanceId} {source} " +
                $"{Environment.NewLine}\t{error.ToString().Replace(Environment.NewLine, $"{Environment.NewLine}\t")}");
        }

        public static void LogDebug(this ILog log, int instanceId, string source, string message)
        {
            log.Debug($"{instanceId} {source} {message.Replace(Environment.NewLine, $"{Environment.NewLine}\t")}");
        }

        public static void LogInfo(this ILog log, int instanceId, string source, string message)
        {
            log.Info($"{instanceId} {source} {message.Replace(Environment.NewLine, $"{Environment.NewLine}\t")}");
        }

        public static TResult LogLongProcessing<TResult>(this ILog log, int instanceId, string source, Func<TResult> method, Func<TResult, string> methodFinalizer)
        {
            var stopWatch = new Stopwatch();
            stopWatch.Start();

            TResult result = default(TResult);

            try
            {
                result = method();

                return result;
            }
            finally
            {
                stopWatch.Stop();

                var message = methodFinalizer(result);

                if (stopWatch.Elapsed.TotalSeconds > 15)
                    log.Info($"{instanceId} {source} {message.Replace(Environment.NewLine, $"{Environment.NewLine}\t")}");
            }
        }

        public static void LogLongProcessing(this ILog log, int instanceId, string source, Action method, Func<string> methodFinalizer)
        {
            var stopWatch = new Stopwatch();
            stopWatch.Start();

            string message = "";
            try
            {
                method();

                message = methodFinalizer();
            }
            finally
            {
                stopWatch.Stop();

                if (stopWatch.Elapsed.TotalSeconds > 15)
                    log.Info($"{instanceId} {source} {message.Replace(Environment.NewLine, $"{Environment.NewLine}\t")}");
            }
        }

        public static void RegisterLogging(this IApplicationBuilder app)
        {
            var logRepository = LogManager.GetRepository(Assembly.GetEntryAssembly());
            XmlConfigurator.Configure(logRepository, new FileInfo("log4net.config"));           
        }

    }
}
