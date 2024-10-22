using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Handlers.WPSubmission
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "DEVELOP");
                Environment.SetEnvironmentVariable("EfoSettings__EfoSubmissionTable", "develop-efo-EfoSubmissionTable-89KUH4J0IUB2");
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVM3YL7NM63");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "2Il7ycpkSCXMDitT+XhJvcQI4ce4+FAWpBpOQfx8");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEEIaCXVzLWVhc3QtMiJHMEUCIHLWMX8yavc42knStUDpS7x5UIpkbBnCFkTpPyuQluR+AiEAkN9raiwI2JagXOTlYu69+x00+rEzLrEwLuMZb8+eKW0qogMIq///////////ARAAGgwyMDQxMTg4NTA5MDUiDEIA5mT9lt6b/c/ntCr2AjycuHBe3K0ChUr+L2yC+iq8O3ab1+URdvyYH82GE2GuWTEjab52MqTdQw+QzoXHtiVkk1mHkUBDi9YGSslBu8lP74TQIw/vuycL/SDeC3tK8D9dbC+IvpEVoT/ORwVsrORIlzP+ESY3SCCUwEbFjH50bJeRwF8E3790yhq2mCMg3KD7bEHURNETh6oi1oc72G2IO1ly6Pc8s3t1HKQHjcJNtgnYX3rc/qT6qYo9Qf21nPM2VgcJ+THXUnUNFwgzyuN8CSjodasHQQEYcZ1tqnr5kRKPKjibHhqhiT/f6tqv907f+bZz5dJp6tLOiPkEnqbppnnV2aa+/VfU407CPo4wtnBeK//6SSmh+PuvCep+fAH4RPfk+iHveoXfZaa9AOseb7GSNyXM6j1s0XAdu6v0jxayKk8JPd697gBdksViO65OHuoGbYzTQjPerqU4AI6QnLQv+m13BpK+Lzs3+XTxk6QCKnXXuWLGS88XG4YKcu2v00YSMM7S37gGOqYBpdh+2zGga+14Zp0Y64oTIkMMKsF+mhaO9BPVDYYRkXC3jfut7BI/6CUK00sIIOElHXugcYOYSNw9ikp1WEfgm60oqF9QIM2Ole4gkjHALyUBeaIPeUPQiDCvhcer4sglZ87lNiibi7+Qz2W0KJGpdkhUlxqjtGwaHE648s9oXCUGCLPyHh3vI2Gp3LkzuBa8svl24DkwyjGayDm/I8iO7AhOTqmvhQ==");
                Environment.SetEnvironmentVariable("EfoSettings__EntryPayloadInSeconds", "3600");

                var func = new Function();
                func.FunctionHandler(null, null);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }
    }
}
