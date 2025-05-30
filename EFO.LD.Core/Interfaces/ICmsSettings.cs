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
        string SiteUrl { get; set; }
        string SiteName { get; set; }
        int WorkspaceId { get; set; }        
        string ProcessLeadsListQueueUrl { get; set; }
        string ProcessLeadsListDLQQueueUrl { get; set; }
        string ProcessAdestaEventQueueUrl { get; set; }
        string ProcessAdestaEventDLQQueueUrl { get; set; }
        string SaveLeadQueueUrl { get; set; }
        string SaveLeadDLQQueueUrl { get; set; }
        string ProcessLeadQueueUrl { get; set; }
        string ProcessLeadDLQQueueUrl { get; set; }
    }
}
