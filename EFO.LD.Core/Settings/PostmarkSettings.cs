using EFO.LD.Core.Interfaces;

namespace EFO.LD.Core.Settings
{
    public class PostmarkSettings : IPostmarkSettings
    {
        public string PostmarkServerToken { get; set; }
        public string PostmarkSender { get; set; }   
    }
}
