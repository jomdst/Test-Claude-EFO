using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface IEventBridgeSettings
    {
        string AccessKeyID { get; set; }
        string SecretAccessKey { get; set; }
        string SessionToken { get; set; }
        string Region { get; set; }
        string EventBusName { get; set; }
        string DetailType { get; set; }
        string Source { get; set; }
    }
}
