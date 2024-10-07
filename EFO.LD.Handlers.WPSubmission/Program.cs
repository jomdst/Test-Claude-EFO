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
                Environment.SetEnvironmentVariable("EfoSettings__AccessKey", "ASIAS7BTOPVM2TPYSKPV");
                Environment.SetEnvironmentVariable("EfoSettings__SecretKey", "AXIh+cEPZ/T0JBdeiBZjPqC7isoTa3W87FvjrQyq");
                Environment.SetEnvironmentVariable("EfoSettings__SessionToken", "IQoJb3JpZ2luX2VjENb//////////wEaCXVzLWVhc3QtMiJHMEUCIQDDgctNJT6U6GxIHWob55wBOrp2CP5i/NQbyhvPrfmyCwIgEtFH3iJIJ6gRQTj6FxjBkseMl2+98odwhrzT/Bb5yrgqmQMILxAAGgwyMDQxMTg4NTA5MDUiDGD4SCgdyVqjuYOAhSr2An50hvlD4+RW8Hq9oZ4+zVEO0Sw4iC4XY3DizEVm/wIEa5gGQvjT0YJzvlqqbOu5fvHOvZllagHgLJqZcONrr7MxoVOfHonaNhvJeUnUnBjC/6lde1bLheADPkzb6QQ1esLqnaWHXsbk9LQEhqiv5wdCAbQuo3nX3zyv37QxTu4nHdnqKSxgDUcJQM1haDCzHQz/SKJvOG/mTRrINt7tHFVlR/1V4QToNDO72MVdgDGkiSbofX6BGeVQrAC/cTrXRRyW9zAFb907s+9Tet49CTe6vzYCZtDhrikFT+bSNSjPHaDMQ0dnZ2hXaqW3RrnJ9+ryCzRUPaMKszNBtMwtkjtUEc48xp+SqFj1C9vK157+CxsIdb0GVEp/t9sEjq+pQTQmCutJyHKfVt8INMeZtBATMjXyrPNUxkLkMSjEVKOfbwWEbRoPaDv0/MZ8ML6tIrPija52+O6SvUk80YrtVBu3iTsn5mNtboMTgZLC8ZEPPpuyW0BuMI7cj7gGOqYBwzWWZQpNLQ2M6q7eMzk5UbGgOnVhfSYHTy1pRZjkyk9IwGUbdka7730emzBvzDj/rvwn827BgeG6cxmMZQER+qKR0l94Gvd5fIB+hNYNnHjo/eeQARksfbcEbD5uJRFwweH6N+a+ADgyrcjFPCRWsCDBR9vQrCe9IbKc7aHV0057T6NND9i1qvh2MTzlkW35+SXqki1Pg0a30KhBpVwbM9wSVE//tg==");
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
