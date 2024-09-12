using EFO.LD.Core.Constants;
using EFO.LD.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFO.LD.Core.Interfaces
{
    public interface ICmsGateway
    {
        string PostWhitePaper(WhitePaperCMSModel whitePaper, IEnumerable<DeletedWpModel> deletedWpLpList);

        void PostLandingPage(WhitePaperCMSModel whitePaper, IEnumerable<DeletedWpModel> deletedWpLpList);

        int PostCategory(int acfId, string name, int parentCMSId);

        void PostCompanies(List<Company> companies, int? siteId);

        void PostTags(List<WhitePaperTag> whitePaperTags);
        
        IEnumerable<WhitePaperCMSModel> GetWhitePaperLandingPageIdsByCid(int campaignId, string route, int page = 1);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="whitePaperId"></param>
        /// <param name="status"></param>
        /// <param name="route"></param>
        /// <param name="type">1-whitepaper, 2-landingpage</param>
        /// <returns></returns>
        DeletedWpModel UpdateWhitePaperStatus(int whitePaperId, CmsStatusEnum status, string route, int type);

        Dictionary<string, string> GenerateRequestHeaders();

        ICmsSettings SiteSettings { get; set; }

        IEnumerable<WhitePaperCMSModel> GetWhitePaperLandingPageById(int wpId, string route, int page = 1);
    }
}
