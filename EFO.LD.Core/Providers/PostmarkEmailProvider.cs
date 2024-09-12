using EFO.LD.Core.Interfaces;
using log4net;
using Polly;
using PostmarkDotNet;
using System;
using System.Reflection;
using System.Threading.Tasks;

namespace EFO.LD.Core.Providers
{
    public class PostmarkEmailProvider : IEmailProvider
    {
        static readonly ILog _log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        IPostmarkSettings _postMarkSettings;

        public PostmarkEmailProvider(IPostmarkSettings postMarkSettings)
        {
            _postMarkSettings = postMarkSettings;
        }

        public void SendEmail(string toEmail, string subject, string body)
        {
            try
            {
                var emailInfoLess = $"[To] : {  toEmail.Replace(";", ",") }, [From] : {_postMarkSettings.PostmarkSender}, [Subject]:{subject}";
                var emailInfo = $"{emailInfoLess}, [MailBody] : {body}";


                ISyncPolicy _retryPolicy = Policy
                   .Handle<Exception>()
                   .WaitAndRetry(2,
                       (retryAttempt, context) =>
                       {
                           _log.Info($"Request failed. Retry attempt {retryAttempt}, time:{DateTime.Now.ToString("HH:mm:ss")} EmailInfo - {emailInfo},  correlationId:[{context.CorrelationId.ToString()}], ");
                           return TimeSpan.FromMilliseconds(1000 * Math.Pow(2, retryAttempt)); ;
                       }
                   );


                _retryPolicy.Execute((context) =>
                {
                    //PostmarkMessageAttachment att = new PostmarkMessageAttachment(attatchment, filename, contentType, null);
                    //ICollection<PostmarkMessageAttachment> attatchments = new List<PostmarkMessageAttachment>() { att };

                    var message = new PostmarkMessage
                    {
                        To = toEmail.Replace(";", ","),
                        From = _postMarkSettings.PostmarkSender,
                        Subject = subject,
                        TextBody = body
                    };

                    var client = new PostmarkClient(_postMarkSettings.PostmarkServerToken);

                    var taskSend = Task.Run(() => client.SendMessageAsync(message));
                    taskSend.Wait();

                    if (taskSend.Result.Status != PostmarkStatus.Success)
                        throw new Exception($"EmailInfo - {emailInfo}, Result - {taskSend.Result.Message}, correlationId:[{context.CorrelationId.ToString()}]");

                }, new Context());

                _log.Info($"PowerBI export email sent. EmailInfo - {emailInfoLess}");

            }
            catch (Exception ex)
            {
                _log.Error("PowerBI export failed to send email.", ex);
            }
        }
    }
}
