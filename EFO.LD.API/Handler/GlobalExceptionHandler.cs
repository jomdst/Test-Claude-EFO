using Amazon.Lambda.Core;
using EFO.LD.API.Models;
using EFO.LD.Core.Models;
using log4net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace EFO.LD.API.Handler
{
    public class GlobalExceptionHandler : ExceptionFilterAttribute //ExceptionHandler
    {
        readonly ILog _log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public override void OnException(ExceptionContext context)
        {

            var requestMethod = context.HttpContext.Request.Path.ToString();

            if (context.Exception is AggregateException)
            {
                context.Exception = ((AggregateException)context.Exception).Flatten();
            }

            StringBuilder exceptionMessage = new StringBuilder();
            exceptionMessage.Append((context.Exception.InnerException == null) ? context.Exception.Message : context.Exception.Message + ". " + context.Exception.InnerException.Message);
            exceptionMessage.Append(context.Exception.StackTrace);
            exceptionMessage.Append((context.Exception.InnerException != null) ? context.Exception.InnerException.StackTrace : string.Empty);

            context.HttpContext.Request.EnableBuffering();
            using (var reader = new StreamReader(context.HttpContext.Request.Body))
            {
                context.HttpContext.Request.Body.Seek(0, SeekOrigin.Begin);
                var body = reader.ReadToEnd();

                LambdaLogger.Log($"[Exception] Method : {requestMethod}{Environment.NewLine + Environment.NewLine} " +
                    $"Body:{body}{Environment.NewLine + Environment.NewLine} " +
                    $"ExceptionType:{context.Exception.GetType().ToString()}{Environment.NewLine + Environment.NewLine} " +
                    $"ExceptionInfo: {exceptionMessage}");

                context.HttpContext.Request.Body.Seek(0, SeekOrigin.Begin);
            }

            // if not RulesEngineException put a generic error message.
            context.Result = new OkObjectResult(new ResponseModel
            {
                Status = Status.Failed,
                ErrorMessage = context.Exception.Message // : $"Failed. Please check logs for more information."
            });

        }
    }
}
