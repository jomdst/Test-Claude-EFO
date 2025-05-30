using System.Linq;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Extensions;
using EFO.LD.Repositories.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;

namespace EFO.LD.Repositories.EntityFramework.Repositories
{
    public partial class AdestraRepository
    {
        #region Adestra Events
        public PaginatedResultDto<AdestraEventDto> GetAdestraEvents(PaginationDto dto)
        {
            var response = new PaginatedResultDto<AdestraEventDto>();

            UseReaderDataContext(ctx =>
            {
                response = ctx.AdestraEvents
                              .AsNoTracking()
                              .Where(w => !w.IsDeleted)
                              .OrderBy(ord => ord.Id)
                              .PageQuery(dto)
                              .Select(s => _mapper.Map<AdestraEventDto>(s));

            });

            return response;
        }

        public AdestraEventDto GetAdestraEvent(int id)
        {
            AdestraEventDto response = null;

            UseReaderDataContext(ctx =>
            {
                response = ctx.AdestraEvents
                              .AsNoTracking()
                              .Where(w => w.Id == id)
                              .Select(s => _mapper.Map<AdestraEventDto>(s))
                              .FirstOrDefault();

            });

            return response;
        }

        public AdestraEventDto GetAdestraEvent(int workspaceId, int launchId, int contactId)
        {
            AdestraEventDto response = null;

            UseReaderDataContext(ctx =>
            {
                response = ctx.AdestraEvents
                              .AsNoTracking()
                              .Where(w => !w.IsDeleted && w.WorkspaceId == workspaceId && w.LaunchId == launchId && w.ContactId == contactId)
                              .Select(s => _mapper.Map<AdestraEventDto>(s))
                              .FirstOrDefault();

            });

            return response;
        }

        public AdestraEventDto CreateOrUpdateAdestraEvent(AdestraEventDto dto)
        {
            long createdBy = dto.CreatedBy == 0 ? 1 : dto.CreatedBy;

            AdestraEventDto response = null;

            var newEvent = _mapper.Map<AdestraEvent>(dto);
            newEvent.IsDeleted = false;

            UseWriterDataContext(ctx =>
            {
                var foundEvent = ctx.AdestraEvents
                                   .AsNoTracking()
                                   .Where(w => w.Id == dto.Id && !w.IsDeleted)
                                   .FirstOrDefault();

                if (foundEvent == null)
                {
                    ctx.AdestraEvents.Add(newEvent);
                    newEvent.FillCreated(createdBy);
                    newEvent.FillUpdated(createdBy);

                    ctx.SaveChanges();

                    response = _mapper.Map<AdestraEventDto>(newEvent);
                }
                else
                {
                    foundEvent.LeadListItemId = dto.LeadListItemId;
                    foundEvent.ContactId = dto.ContactId;
                    foundEvent.WorkspaceId = dto.WorkspaceId;
                    foundEvent.CampaignId = dto.CampaignId;
                    foundEvent.LaunchId = dto.LaunchId;
                    foundEvent.TimeStamp = dto.TimeStamp;
                    foundEvent.EventType = dto.EventType;
                    foundEvent.LinkUrl = dto.LinkUrl;
                    foundEvent.IsDeleted = dto.IsDeleted;

                    foundEvent.FillUpdated(createdBy);

                    ctx.AdestraEvents.Update(foundEvent);

                    ctx.SaveChanges();

                    response = _mapper.Map<AdestraEventDto>(foundEvent);
                }

            });

            return response;
        }

        public AdestraEventDto AddAdestraEvent(AdestraEventDto dto)
        {
            long createdBy = dto.CreatedBy == 0 ? 1 : dto.CreatedBy;

            AdestraEventDto response = null;

            var newEvent = _mapper.Map<AdestraEvent>(dto);
            newEvent.IsDeleted = false;

            UseWriterDataContext(ctx =>
            {
                var foundEvent = ctx.AdestraEvents
                                   .AsNoTracking()
                                   .Where(w => w.Id == dto.Id && !w.IsDeleted)
                                   .FirstOrDefault();

                if (foundEvent == null)
                {
                    ctx.AdestraEvents.Add(newEvent);
                    newEvent.FillCreated(createdBy);
                    newEvent.FillUpdated(createdBy);

                    ctx.SaveChanges();

                    response = _mapper.Map<AdestraEventDto>(newEvent);
                }
                
            });

            return response;
        }

        public AdestraEventDto UpdateAdestraEvent(AdestraEventDto dto)
        {
            long createdBy = dto.CreatedBy == 0 ? 1 : dto.CreatedBy;
            AdestraEventDto response = null;

            UseWriterDataContext(ctx =>
            {
                var foundEvent = ctx.AdestraEvents
                                   .AsNoTracking()
                                   .Where(w => w.Id == dto.Id && !w.IsDeleted)
                                   .FirstOrDefault();

                if (foundEvent != null)
                {
                    foundEvent.LeadListItemId = dto.LeadListItemId;
                    foundEvent.ContactId = dto.ContactId;
                    foundEvent.WorkspaceId = dto.WorkspaceId;
                    foundEvent.CampaignId = dto.CampaignId;
                    foundEvent.LaunchId = dto.LaunchId;
                    foundEvent.TimeStamp = dto.TimeStamp;
                    foundEvent.EventType = dto.EventType;
                    foundEvent.LinkUrl = dto.LinkUrl;
                    foundEvent.IsDeleted = dto.IsDeleted;

                    foundEvent.FillUpdated(createdBy);

                    ctx.AdestraEvents.Update(foundEvent);

                    ctx.SaveChanges();

                    response = _mapper.Map<AdestraEventDto>(foundEvent);
                }
            });

            return response;
        }
        #endregion
    }
}
