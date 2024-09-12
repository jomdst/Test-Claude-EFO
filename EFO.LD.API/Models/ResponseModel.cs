using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.API.Models
{
    public class ResponseModel
    {
        public Status Status { get; set; }

        public string ErrorMessage { get; set; }

        public int RecordCount { get; set; }

        public dynamic Data { get; set; }
    }

    public enum Status : byte
    {
        Success = 1,
        Failed = 0
    }
}
