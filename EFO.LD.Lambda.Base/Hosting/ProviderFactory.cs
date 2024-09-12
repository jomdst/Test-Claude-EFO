using System;
using System.Collections.Generic;
using System.Text;

namespace EFO.LD.Lambda.Base
{
    public class ProviderFactory
    {
        public static IServiceProvider? Factory { get; set; }

        public static TService? Resolve<TService>() where TService : class
        {
            return (Factory is null) ? null : Factory.GetService(typeof(TService)) as TService;
        }
        public static T? CreateProvider<T>(string concreteType = "") where T : class
        {
            return (Factory is null) ? null : Factory.GetService(typeof(T)) as T;
        }
    }
}
