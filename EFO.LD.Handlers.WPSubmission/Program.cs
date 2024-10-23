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
                Environment.SetEnvironmentVariable("EfoSettings__ProcessLeadQueueUrl", "https://sqs.us-east-2.amazonaws.com/204118850905/develop-efo-ProcessLeadQueue-jf49qggUCG03");
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVM66SBE42A");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "hXOfF78sNsFTWg4LviXkZqK2j9io7v6T5EgV5n9h");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEFAaCXVzLWVhc3QtMiJHMEUCIEdu/hiUssbjI3VVVnV2umNOaCfQut2WSh4Ic+IoqDPkAiEA0n2bedM4o9JvPMbnNdvRJBfXrV41NJyyLztxJqsZHD4qogMIuv//////////ARAAGgwyMDQxMTg4NTA5MDUiDM5W6B78kXsla2JIbyr2AhsrHQ7IgXWTko2huq54XVxY2SrCcjxaER6t+mNaEVhjd1rgCqocNPwI8I92ki19XnAaBVp9wTFWqOo1nse7vQvSnC+QAa18+sC5QkptH13HKKB0it3gFy2n+oHPZpozSDXsOgCQQnglegw5bBspQ4KE0yKSKB2b99D4cMIl8wAFBTd1Xkl+W4l3EL98vVOSRMfc4uEHhYA2SaX/blFf3x20x9a2KKKlYqrdTu15fmOZLGzFW0/WJuW6BSikvYZQLeaHkVuWFA7ULUyvQxxx0y03FOrkprYbrK0XK296RbA4MoWHyd1m/Mq8fiwyVwU9DOn4I5hVMn2DSHX6obfdXKLoLmjjeeT5cHYjJqAKAbOea6bYaobjFbM0K1cq9ZyodaYYka5Z+JqktLSxGz0zyQkDcfCZyVe46P6aS7Tp7C2rq8/Rk10CQIzlJ4NrGPA3lZZ0V7yMn5an3jPrT59Gr3SLaWcUiL2amBgL7m7Hy5rT6kovV2tUMLrn4rgGOqYBqRf8ED12RcOPKde6AUgsSYTR8amGy6wCiWvhAHurXLs0WNMWOphwhWhiqY/t8hslcqJRyRgqrn1MFMiiyy+pCDu7tJS75rgoAH6oAkZqt54ZRWhRXP+xVkermXdRU0yP5lYw81BPQpbZN5nY4eYJqTb27hD8Sde7xbMDXGAbfa6+nxdeNoWlLaCc5cVDrL0PWvPVoIECQycGGhi0V0F88ch3HJhDPQ==");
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
