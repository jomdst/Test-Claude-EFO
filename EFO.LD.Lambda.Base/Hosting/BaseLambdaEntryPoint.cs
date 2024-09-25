using EFO.LD.Lambda.Base.Utils;
using log4net;
using log4net.Config;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Amazon.SQS.Model;
using Amazon.SQS;
using Amazon;
using EFO.LD.Lambda.Base.Settings;
using Amazon.CloudWatch;
using Amazon.CloudWatch.Model;

namespace EFO.LD.Lambda.Base
{

    public class DependencyResolver
    {
        public IServiceProvider ServiceProvider { get; }
        public Action<IServiceCollection> RegisterServices { get; }

        public DependencyResolver(Action<IServiceCollection> registerServices = null)
        {
            // Set up Dependency Injection
            var serviceCollection = new ServiceCollection();
            RegisterServices = registerServices;
            ConfigureServices(serviceCollection);
            ServiceProvider = serviceCollection.BuildServiceProvider();
            ProviderFactory.Factory = ServiceProvider;
        }
        private void ConfigureServices(IServiceCollection services)
        {
            RegisterServices?.Invoke(services);
        }
    }

    public class BaseLambdaEntryPoint<THandler> where THandler : IHandler
    {
        private DependencyResolver resolver;
        //static readonly ILog _log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        private int _instanceId;

     
        static BaseLambdaEntryPoint()
        {
        }

        protected BaseLambdaEntryPoint()
        {
            InitilizeRuntime();         
        }

        private void InitilizeRuntime()
        {
            resolver = new DependencyResolver(RegisterServicesCore);
            RegisterLogging();
        }

        private static void RegisterLogging()
        {
            var logRepository = LogManager.GetRepository(Assembly.GetEntryAssembly());
            XmlConfigurator.Configure(logRepository, new FileInfo("log4net.config"));
        }

        protected virtual void RegisterServicesCore(IServiceCollection services)
        {
            // ensure we add this here instead of derived
            //services.AddSingletonTraced<IMetricsPublisher, MetricsPublisher>();
            // allow override for derived registration
            RegisterServices(services);
        }

        protected virtual void RegisterServices(IServiceCollection services)
        {
        }

        protected async Task<TResult> ExecuteAsync<TResult>(Func<THandler, Task<TResult>> onExecute) where TResult : class
        {
            var serviceProvider = resolver.ServiceProvider;
            //string source = "Execute<TResult>";

            TResult result = null;

            try
            {
                var serviceScopeFactory = serviceProvider.GetService<IServiceScopeFactory>();
                using (var scope = serviceScopeFactory.CreateScope())
                {
                    var handler = scope.ServiceProvider.GetRequiredService<THandler>();

                    //var metricsPublisher = scope.ServiceProvider.GetRequiredService<IMetricsPublisher>();
                    //MetricUtils.ClearMetrics();

                    await Utilities.TraceScopedSegment(handler.GetType().FullName ?? string.Empty, async () =>
                    {
                        result = await onExecute(handler);
                    });

                    if (handler is IDisposable)
                    {                     
                        if (handler != null)
                        {
                            ((IDisposable)handler).Dispose();
                        }                       
                    }                   
                }
            }
            catch (Exception ex)
            {
                //_log.LogError(_instanceId, source, ex);
                throw;
            }

            return result;
        }

        protected void Execute(Action<THandler> onExecute)
        {
            var serviceProvider = resolver.ServiceProvider;
            string source = "Execute<TResult>";

            try
            {
                var serviceScopeFactory = serviceProvider.GetService<IServiceScopeFactory>();
                using (var scope = serviceScopeFactory.CreateScope())
                {
                    var handler = scope.ServiceProvider.GetRequiredService<THandler>();

                    onExecute(handler);

                    if (handler is IDisposable)
                    {
                        (handler as IDisposable).Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                //_log.LogError(_instanceId, source, ex);
                throw;
            }
        }

        protected TResult Execute<TResult>(Func<THandler, TResult> onExecute) where TResult : class
        {
            var serviceProvider = resolver.ServiceProvider;
            string source = "Execute<TResult>";

            TResult result = null;
            Console.WriteLine("BaseLambdaEntryPoint.Execute");
            try
            {
                var serviceScopeFactory = serviceProvider.GetService<IServiceScopeFactory>();
                using (var scope = serviceScopeFactory.CreateScope())
                {
                    var handler = scope.ServiceProvider.GetRequiredService<THandler>();

                    //var metricsPublisher = scope.ServiceProvider.GetRequiredService<IMetricsPublisher>();
                    //MetricUtils.ClearMetrics();

                    Utilities.TraceScopedSegment(handler.GetType().FullName ?? string.Empty, () =>
                    {
                        result = onExecute(handler);
                    });

                    if (handler is IDisposable)
                    {
                        if (handler != null)
                        {
                            ((IDisposable)handler).Dispose();
                        }
                    }                   
                }
            }
            catch (Exception ex)
            {
                //_log.LogError(_instanceId, source, ex);
                Console.WriteLine(ex.ToString());
                throw;
            }

            return result;
        }

        protected void DeleteMessage(string receiptHandle, string queue)
        {
            DeleteMessageRequest request = new DeleteMessageRequest();

            //_client.GetQueueUrlAsync(new GetQueueUrlRequest
            //{ 

            //})

            //request.


            //_sqsClient.DeleteMessageAsync(new DeleteMessageRequest
            //{
            //    //QueueUrl = _settings.QueueURL,
            //    ReceiptHandle = receiptHandle
            //});
        }

        protected string ResetAlarm(string alarmName)
        {           
            try
            {
                AmazonCloudWatchClient client = new AmazonCloudWatchClient(Amazon.RegionEndpoint.USEast2);

                var alarmRequest = new SetAlarmStateRequest();
                alarmRequest.AlarmName = alarmName;
                alarmRequest.StateValue = StateValue.OK;
                alarmRequest.StateReason = "just for triggering";

                var alarm = client.SetAlarmStateAsync(alarmRequest).GetAwaiter().GetResult();

               
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error changing alarmstate. AlarmName[{alarmName}]  Exception: {ex.Message}, StackTrace: {ex.StackTrace}");
            }

            return "ok";
        }
        //protected async Task<string> GetQueueURL(string queueARN)
        //{
        //    var queueArray = queueARN.Split(':');

        //    var queueName = queueArray.GetValue(queueArray.Length - 1);

        //    if (queueName is not null)
        //    {

        //        var queueURL = await _sqsClient.GetQueueUrlAsync(queueName.ToString());

        //        return queueURL.QueueUrl;
        //    }

        //    return string.Empty;


        //}
    }
}
