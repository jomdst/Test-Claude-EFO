using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models.Base
{
    public class BaseResponseModel<T> where T : class, new()
    {
        protected BaseResponseModel()
        {
            Data = new T();
            Errors = Enumerable.Empty<string>();
        }
        public T Data { get; set; }
        public IEnumerable<string> Errors { get; set; }
        public bool HasErrors { get => Errors.Any(); }
    }

    public class BaseResponseModel<T, TError> where T : class, new()
    {
        protected BaseResponseModel()
        {
            Data = new T();
            Errors = Enumerable.Empty<TError>();
        }
        public T Data { get; set; }
        public IEnumerable<TError> Errors { get; set; }
        public bool HasErrors { get => Errors.Any(); }
    }

    public class BaseChangeTrackedResponseModel<T> : BaseResponseModel<T> where T : class, new()
    {
        public bool HasChanges { get; set; }
    }
}
