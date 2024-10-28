using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class EventBridgeScheduleRequestModel
    {
        public string EventBusName { get; set; }
        public string RuleName { get; set; }
        public string CronExpression { get; set; }
        public bool State { get; set; }
    }
}
