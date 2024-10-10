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
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVMXXM4EZRG");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "2PEPPLE+mZpx+RM61lTFvwCaaCsXgdpl9vKk16Li");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjEBgaCXVzLWVhc3QtMiJIMEYCIQDI8smVuDZwLYGOuCVFfEMgi8edtRny/RTfDEp8mt/RcQIhAJ1Bjs8pozBFpZGqNitLJs1X+dlaNH5cOIsbPK00JRPPKpkDCHEQABoMMjA0MTE4ODUwOTA1IgwlOfJoJMdcDoObONcq9gJ9OYrI8iI8AWn9HjSIasZNI+/K/RADRdc2geH5seEw0EXmZmLP5oJjV3qElQqRiYYTPa+dhVt1InDro+mIY+6vAinxa3odxVOdrE3qhoWlUUDsyYbPIkCq9Fi6JncyianSeX7f8TObpnH8qaqtpO8UqmyJjf5txCXv8TJpAK7N34fVsnEJGB1jricz85kFO7X50RPQNCNwUy0bzTH4YAEAziY93AhlkWwfmrPpCWg05GMb5gqdZsVzD0Ik25eRO6iiEr5yhXND9Yt9RQzrQ6b6VzzrXIhLVZx7fWoatnk30nAQYcuLQuIDK89TQa9o06bPxcvUllbO5txJbZVKeBDaWOxA+iUQxpYz2vkEMZhlVI4q8AAKe8m057UUUoaNT/ne44e0MsJmDZkxfL74AsRpiBXWrRrbRbX0G6KvArJ1uqUYrDEBOASwp/FfKEFJgOb3jQSKzwyzJwBPTbhutCulp0HrSdxPWROJvDNlMSWZDevxWxXfWjD5iZ64BjqlAZ3nUUEzLcSQb4cA5b4gJcmlqOwlaj4XKBuHQUK279Cw/kjvjAfTKoHHEYHKoh4z7W0CKfrexQRBhnTTrKOyc6hGg7D9av3eHnMfw+g8TsZM7qLtKt01/hH/onumhxm5daC1Fote1jFtnlbzr0OV8CeKwoMcNV16OpE5UsCbragb4kTYcYye5jTu08boAfsqL9oBL1M1miXDdM0gytq6kIADJZdD7A==");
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
