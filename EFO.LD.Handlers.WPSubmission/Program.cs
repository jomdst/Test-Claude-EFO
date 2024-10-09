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
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVMUYPO624P");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "WFOOHeG/bpZFXBVyMcHEKkiQop4xQ19WAwt+oNqh");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEAQaCXVzLWVhc3QtMiJGMEQCIAyXj+VBSL8jMXdRnAa5oljewwxV9SDLPMtmvKJ8Xs5KAiAHAg6nOabPvUpsNlNEc4q5kMA37taciEVNvvbEjSwZHyqZAwheEAAaDDIwNDExODg1MDkwNSIMjVH9pNaC9BXqFnlEKvYCa1cfRCBrzh8+fGN28uBgC7VON+MCF/r4+140Z3dc0TX8F/jGYare7ByfCz9OqNPx2M58iXuacyI9sgD9ptRMwyoGBoj5E8ti1rXqEiRwn6oZtG3sNfxYA0Irtj3vGt1qLihQ62Bj+vjD4IgckMTo1qS06SHDVZCDlI0ImQWMOAJK1TgWwz6gT0o+6S0EekDrjnv/74K3+tMrXtGsgBrTIywL3FntefKBnlVkLJKxbAF6Lhda7SseqDwh8FzUqoKfJcmELtSL8g0lVBExSd3ddYiUjDZM9kdYzjtugOTnc4KT+MTH2IHMx6QqhQRxTynAWVoK77U1ak6H9zfL/O0HeQWSZLK1QsdBJyjWZZH7qHCWNGPtmbvNnC6aOKzdQiVQA8KaYt58QkoYKRkbihba/diyPfEmnrQNWVSpPj2K6A+1COb3yIoa5agkL0VnepPS2Xq4D5t35n5oxpPmp95DztxlIKQ0S6l5G1wngRDnDEFCl2xr48kw+euZuAY6pwG/bJTtDKo1/fsKqqzDp1DIRLG2fVWPLm6/m69/Jp4sXxYEcG/kLLeO68iwFXWMceGXz0W8t15wDRo6DdCuuGxR3G0QSQ6DGFnvrz1k1y6UTqZxwaIMj9bMD1uvzzkclC722XP2RT86ftwbijlukuiD3Am0wnI0dOcr2bLWzizqvsHfM/OuIYeAmAoCgzWAMPs2pW+vCiC37APyEaHEcvTols3sCR0S8g==");
                Environment.SetEnvironmentVariable("EfoSettings__EntryPayloadInSeconds", "");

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
