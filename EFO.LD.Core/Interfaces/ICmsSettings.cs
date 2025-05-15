using EFO.LD.Core.Settings;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFO.LD.Core.Interfaces
{
    public interface ICmsSiteListSettings
    {
        List<CmsSettings> Sites { get; set; }
    }

    public interface ICmsSettings
    {
        int Id { get; set; }
        string Username { get; set; }
        string Password { get; set; }
        string BaseApiUrl { get; set; }
        public int WorkspaceId { get; set; }
        public string ProcessLeadsListQueueUrl { get; set; }
    }
}
