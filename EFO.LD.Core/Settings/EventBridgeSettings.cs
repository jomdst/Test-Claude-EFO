using EFO.LD.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Settings
{
    public class EventBridgeSettings : IEventBridgeSettings
    {
        public string AccessKeyID { get; set; }
        public string SecretAccessKey { get; set; }
        public string SessionToken { get; set; }
        public string Region { get; set; }
        public string EventBusName { get; set; }
        public string DetailType { get; set; }
        public string Source { get; set; }
    }
}
