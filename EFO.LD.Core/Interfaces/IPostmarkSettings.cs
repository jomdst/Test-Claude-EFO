using System;
using System.Collections.Generic;
using System.Text;

namespace EFO.LD.Core.Interfaces
{
    public interface IPostmarkSettings
    {
        string PostmarkServerToken { get; set; }
        string PostmarkSender { get; set; }       
    }
}
