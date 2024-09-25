using EFO.LD.Core.Constants;
using EFO.LD.Core.Utils;
using EFO.LD.Lambda.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Handlers.WPSubmission.Handlers
{

    public interface IWPSubmissionHandler : IHandler
    {
        void Handle();
    }

    public class WPSubmissionHandler : IWPSubmissionHandler
    {
        public void Handle() 
        {
            try
            {
                Console.WriteLine($"Call WpEngine API {DateTime.Now}");
            }
            catch (Exception error)
            {
                MetricUtils.RecordCounter(MetricConstants.UNHANDLED_ERROR);
                throw;
            }
        }
    }
}
