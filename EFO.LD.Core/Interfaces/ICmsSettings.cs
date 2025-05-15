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
        int WorkspaceId { get; set; }
        string ProcessLeadsListQueueUrl { get; set; }
        string ProcessLeadsListDLQQueueUrl { get; set; }
    }
}
