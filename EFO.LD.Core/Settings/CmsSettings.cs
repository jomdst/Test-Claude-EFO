using EFO.LD.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFO.LD.Core.Settings
{
    public class CmsSettings : ICmsSettings
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string BaseApiUrl { get; set; }
        public string SiteUrl { get; set; }
        public string SiteName { get; set; }
        public int Id { get; set; }
        public int WorkspaceId { get; set; }
        public string ProcessLeadsListQueueUrl { get; set; }
        public string ProcessLeadsListDLQQueueUrl { get; set; }
        public string ProcessAdestaEventQueueUrl { get; set; }
        public string ProcessAdestaEventDLQQueueUrl { get; set; }
        public string SaveLeadQueueUrl { get; set; }
        public string SaveLeadDLQQueueUrl { get; set; }
        public string ProcessLeadQueueUrl { get; set; }
        public string ProcessLeadDLQQueueUrl { get; set; }
    }

    public class CmsSiteListSettings : ICmsSiteListSettings
    {
        public List<CmsSettings> Sites { get; set; }
    }
}
