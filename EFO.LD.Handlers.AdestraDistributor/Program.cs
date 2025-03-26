using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Handlers.AdestraDistributor
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Environment.SetEnvironmentVariable("ASPNETCORE_ENVIRONMENT", "DEVELOP");
                Environment.SetEnvironmentVariable("EfoSettings__EfoSubmissionTable", "develop-efo-EfoSubmissionTable-89KUH4J0IUB2");
                Environment.SetEnvironmentVariable("EfoSettings__AdestraQueueUrl", "https://sqs.us-east-2.amazonaws.com/204118850905/develop-efo-AdestraSubmissionQueue-RbyGjbigb0Hy");
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVM4PNCCLS7");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "3PR/+mu7QjjRWaP8bkuGbP8OMwgiktCX5qEaYSwr");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEMT//////////wEaCXVzLWVhc3QtMiJHMEUCIQCZpMp0OyEEBLuv42wm5pbP6GaRI7yaWLeXmHSSwotZ3wIgDYuH2GzUwdcSE8NJRfH3Thcuc7oZaVWsIZAGDy0OezcqmQMILRAAGgwyMDQxMTg4NTA5MDUiDKtOzVPBnhHSb3qjlyr2AknfhgZgJ2gLJuTEbeR+y1MJKd8xNY+V6CKQU0WTPd4Gir2INWSG8wvWG1GsN1zL2lLZKxTpFTGJClCUeBXfjn/ZiokWTPZYVE+0MdiZTIQng5z7zz3LtRwfZvQ3nkcV/PrikxZODsnCbRPIoDImgVr2OkeJmXb1QlEuEgRYzYi6EAlIIRRXF6DChCPvsw1HcdNCI+8sbogSBCPtgQotF5gK/YpQj5DCrC7qRuyc0tgQu357p2NDt++VtrWrCqTzOAd94wgrEXTyv+f6tfEjBvoUWbK4hGLNvsIJYiTfx+kWmhs7XAY2/ZIwkzj0olN0g1WECz5rlgo9Mv8QdPNjOEIwexeHw+m9UsT978CmUGk6dVCYQoawiKIZEeOBZwdqsfXC1vUhT/Xs+hywkBkHyr+YRKnuObG3nTZAuE0+5ECq2KWsYsSujDXdX7/9KjS0WzmTx8RxMaTWMIEruxb3E2ee2YqIVsjLq9h0sNzLSAVjLOIGm0hoMM7ej78GOqYBN3YRU68xjW0Im9ySzwZssbYyeylTfCo9pdZQCpMiXKT7PfazhX1gmd3Fz1tF6uhbp61ATUj84AD0jeQdM3fdtD29SAha7qMXLBL59EaFZZxHX5JyDr+P5exweiIYI0PoRzAJQgZXkfIMJBQ627C3KF3ezs+P3/c62zxjgx4jY0IzHfb/ltYpdUZtFJQektbRHAsy38wbb+CxiQbsCubIBrRZNt9Miw==");
                Environment.SetEnvironmentVariable("EfoSettings__EntryPayloadInSeconds", "86400");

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
