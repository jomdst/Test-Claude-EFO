using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using EFO.LD.Core.Dto;
using EFO.LD.Repositories.EntityFramework.Entities;

namespace EFO.LD.Repositories.EntityFramework.Repositories
{
    public partial class AdestraRepository
    {
        public List<WhitepaperDto> SearchWhitepaper(int campaignId, int whitepaperId)
        {
            return SearchWhitepaper(x => x.CampaignId == campaignId && x.WhitepaperId == whitepaperId);
        }

        public List<WhitepaperDto> SearchWhitepaper(int campaignId, int whitepaperId, int siteId)
        {
            return SearchWhitepaper(x => x.CampaignId == campaignId && x.WhitepaperId == whitepaperId && x.SiteId == siteId);
        }

        public List<WhitepaperDto> SearchWhitepaper(Expression<Func<Whitepaper, bool>> exppression)
        {
            var whitePaperListDto = new List<WhitepaperDto>();

            UseReaderDataContext(ctx =>
            {
                var existingWhitepaper = ctx.Whitepapers
                     .Where(exppression)
                     .GroupBy(
                         w => new { w.WhitepaperId, w.CampaignId, w.Title },
                         w => w.SiteId,
                         (key, g) => new WhitepaperDto
                         {
                             WhitepaperId = key.WhitepaperId,
                             CampaignId = key.CampaignId,
                             Title = key.Title,
                             SiteIds = g.ToArray()
                         })
                     .ToList();

                if (existingWhitepaper != null)
                {
                    whitePaperListDto.AddRange(existingWhitepaper);
                }
            });

            return whitePaperListDto;
        }
    }
}