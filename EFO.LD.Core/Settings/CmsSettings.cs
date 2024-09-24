using System;
using System.Collections.Generic;
using System.Text;

namespace EFO.LD.Core.Interfaces
{
    public class CmsSettings : ICmsSettings
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string BaseApiUrl { get; set; }
        public int Id { get; set; }       
    }
    public class CmsSiteListSettings : ICmsSiteListSettings
    {
        public List<CmsSettings> Sites { get; set; }
    }
}
