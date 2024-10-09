using Amazon.SQS.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface ISQSPublisher
    {
        Task<SendMessageResponse> PublishMessage(SendMessageRequest message);
    }
}
