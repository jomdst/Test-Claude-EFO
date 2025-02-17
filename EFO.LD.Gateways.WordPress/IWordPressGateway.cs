using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace DSG.Analaytics.Gateways.WordPress
{
    public interface IWordPressGateway
    {
        Dictionary<string, string> GenerateRequestHeaders();
        JToken WordPressGet(string baseapiUrl, string route);
        JToken SearchCampaignByCampaignId(string baseapiUrl, string route);
        JToken GetFormFields(string baseapiUrl, string route);
        JToken WordPressPost(string baseapiUrl, string route, string serializedPayload);
        ICmsSettings SiteSettings { get; set; }
    }
}
