using AutoMapper;
using EFO.LD.Core.Dto;
using EFO.LD.Repositories.EntityFramework.Entities;

namespace EFO.LD.Repositories.EntityFramework.Loaders
{
    public class AutoMapperLoader
    {
        public static IMapper Load()
        {
            var config = new MapperConfigurationExpression();

            // DTO to Model

            // Entity to DTO
            config.CreateMap<CID70523, CID70251Dto>(MemberList.None).ReverseMap();
            config.CreateMap<AdestraConfiguration, AdestraConfigurationDto>(MemberList.None).ReverseMap();
            config.CreateMap<AdestraWorkspace, AdestraWorkspaceDto>(MemberList.None).ReverseMap();
            config.CreateMap<WPSetting, WPSettingDto>(MemberList.None).ReverseMap();
            config.CreateMap<LeadReprocessing, LeadReprocessingDto>(MemberList.None).ReverseMap();
            config.CreateMap<AdestraLeadsListHeader, AdestraLeadsListHeaderDto>(MemberList.None).ReverseMap();
            config.CreateMap<AdestraList, AdestraListDto>(MemberList.None).ReverseMap();
            config.CreateMap<AdestraLeadsListItem, AdestraLeadsListItemDto>(MemberList.None).ReverseMap();
            config.CreateMap<AdestraEvent, AdestraEventDto>(MemberList.None).ReverseMap();
            config.CreateMap<LeadsListCrawler, LeadsListCrawlerDto>(MemberList.None).ReverseMap();
            config.CreateMap<ReprocessLeads, ReprocessLeadsDto>(MemberList.None).ReverseMap();
            config.CreateMap<ConvertrPublisherField, ConvertrPublisherFieldDto>(MemberList.None).ReverseMap();
            config.CreateMap<UploadedConvertrFiles, UploadedConvertrFilesDto>(MemberList.None).ReverseMap();
            config.CreateMap<UploadedConvertrFileRecords, UploadedConvertrFileRecordsDto>(MemberList.None).ReverseMap();
            config.CreateMap<LeadDownloadDetails, LeadDownloadDetailsDto>(MemberList.None).ReverseMap();
            config.CreateMap<User, UserDto>(MemberList.None).ReverseMap();
			config.CreateMap<LeadAutoUpload, LeadAutoUploadDto>(MemberList.None).ReverseMap();
            config.CreateMap<LeadAutoUploadRecords, LeadAutoUploadRecordsDto>(MemberList.None).ReverseMap();
            config.CreateMap<InvalidLeadsBatchJobLog, InvalidLeadsBatchJobLogDto>(MemberList.None).ReverseMap();
            config.CreateMap<InvalidLead, InvalidLeadDto>(MemberList.None).ReverseMap();
            config.CreateMap<InvalidProcessorJobLead, InvalidProcessorJobLeadDto>(MemberList.None).ReverseMap();

            var mapperConfig = new MapperConfiguration(config);
            mapperConfig.AssertConfigurationIsValid();

            return new Mapper(mapperConfig);
        }
    }
}
