using EFO.LD.Core.Models;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace DSG.Analaytics.Gateways.WordPress
{
    public interface IWordPressGateway
    {
        JToken WordPressGet(string baseapiUrl, string route);
    }
}
