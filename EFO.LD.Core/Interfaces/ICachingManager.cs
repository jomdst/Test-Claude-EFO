using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface ICachingManager
    {
        Task<T> GetOrSetObjectFromCacheAsync<T>(string cacheItemName, Func<Task<T>> objectSettingFunction) where T : class;
        object GetValueFromCache(string key);
        void SetValueToCache(string key, object value);
    }
}
