using System;
using System.Collections.Generic;
using System.Text;

namespace EFO.LD.Core.Interfaces
{
    public interface IEmailProvider
    {
        void SendEmail(string toEmail, string subject, string body);        
    }
}
