using EFO.LD.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface IEventBridgePublisher
    {
        Task<PublishEventResponse> PublishEvent(PublishEventRequest evnt);
    }
}
