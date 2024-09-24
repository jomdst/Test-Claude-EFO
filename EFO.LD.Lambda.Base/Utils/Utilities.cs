//using Amazon.XRay.Recorder.Core;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;

namespace EFO.LD.Lambda.Base.Utils
{
    public static class Utilities
    {
        const int UUID_MAX_LENGTH = 10;
        static JsonSerializerSettings _jsonSerializerSettings = null;

        static Utilities()
        {
            _jsonSerializerSettings = new JsonSerializerSettings
            {
                TypeNameHandling = TypeNameHandling.None,
                ContractResolver = new CamelCasePropertyNamesContractResolver(),
                Converters = new List<JsonConverter> { new StringEnumConverter() }
            };
        }

        public static Task TraceScopedSegment(string segmentName, Action doExecution)
        {
            return TraceScopedSegment(segmentName, () => Task.Run(() => {
                doExecution();
            }));
        }

        public static Task TraceScopedSegment(string segmentName, Func<Task> doExecution)
        {
            doExecution().Wait();
            return Task.CompletedTask;
        }

    }
}
