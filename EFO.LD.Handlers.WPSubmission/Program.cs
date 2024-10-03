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
                Environment.SetEnvironmentVariable("ContentHubSettings__AccessKey", "ASIAS7BTOPVM7I7EVG5N");
                Environment.SetEnvironmentVariable("ContentHubSettings__SecretKey", "yuGeW5szWXassgFBSuIcFSelUXahDpASyORD56YJ");
                Environment.SetEnvironmentVariable("ContentHubSettings__SessionToken", "IQoJb3JpZ2luX2VjEG4aCXVzLWVhc3QtMiJHMEUCIQDyovB7+ij4mLGzLSKem6wGfXQfyhMMT6YqnVYqlwhp8wIgG72FalnpM3nradYdxmsMfYptGo+32DdRgaX0xI1zK1UqogMIt///////////ARAAGgwyMDQxMTg4NTA5MDUiDAoxwldVedwjk5GLECr2Aixm9Lmq0FXIX4Iei2GE27hHGB8mFXDw/s9zJb+2W7oXcZc4AWRetSYIfqNOB7zIjwZSn7LF0J4l2xHqReSixJen4qq1RzdWIElOLWTB6BWeB8lmKS5P+nMCTeUDh5PWv9fW9j67X7wnqBEm1DB4k3RSqyvanOLHVfydxr3Yhwmw972vT7cB8+65lZNHDLSuuoygleLCOQwCXv2seRcZurPlKRDtWd4omFUGTDlmBP56C6FxBUWa/CcM0hmTIsuIntTlt31vx4hJgN/1hud6bA3GZlGuuCnd6pFA4ZwN7+UsGB7Beod5bIScJxs+/b1Iy4gJGQcvtZopo+L/hW2/QxAVnj/T2wAtzh0ztNbIlVjlZ1t7C4fNjRiH8Ggl2Ud6wV5wp6521qFP7YW7AGXZ2OZXTBc80NIdUDF9j6vPkjsi5yurGHzw6QBihmbu3dqsZld4NO1FywTtj3EWVY+Gr2zXYDpxo3nfXEryjTQT/5D1hixnti+4MKvs+LcGOqYBbV/3cDH/7BDDNT3OhQwgBACaTmjuVHpgd1XyRRLhgWCx+uwghjvvCDupgi56opkqYZS/iX7x9IXGRg86f7sIqB4yw5jkVGpQe0PeTHBV3s2LZnSXwDygcaR7a8o7rgcYFxEXiHDxrezKPkVUWRi0/LXTEzsZBa0Cm08k0ONBqadXfyQTvAGni/+46DDg/aW3b1AV9/mhkDBaCvVHB1zHqcg9V2VVPQ==");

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
