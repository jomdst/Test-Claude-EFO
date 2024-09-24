using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.Base
{
    public class ListResponseModel<T>
    {
        public ListResponseModel()
        {
            Data = new ListResponseData<T>();
            Errors = new List<string>();
        }

        public ListResponseData<T> Data { get; set; }
        public List<string> Errors { get; set; }
    }

    public class ListResponseData<T>
    {
        public ListResponseData()
        {
            Items = new List<T>();
        }

        public List<T> Items { get; set; }
        public int Count { get; set; }
        public int TotalCount { get; set; }
    }
}
