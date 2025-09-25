
using AutoMapper;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Adestra;
using EFO.LD.Core.Models.Base;
using EFO.LD.Core.Models.Convertr;
using EFO.LD.Core.Models.ConvertrPublisher;
using EFO.LD.Core.Models.UploadedConvertr;

namespace EFO.LD.Core.Transformation
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            // DTO to Model
            CreateMap<EFOSubmissionDto, EFOSubmissionModel>(MemberList.None).ReverseMap();
            CreateMap<LeadFileTemplateDto, LeadFileTemplateModel>(MemberList.None).ReverseMap();
            CreateMap<PaginatedResultModel<EFOSubmissionDto>, PaginatedResultModel<EFOSubmissionModel>>(MemberList.None).ReverseMap();
            CreateMap<PaginatedResultModel<LeadFileTemplateDto>, PaginatedResultModel<EFOSubmissionModel>>(MemberList.None).ReverseMap();
            //CreateMap<UserDto, UserModel>(MemberList.None).ReverseMap();
            //CreateMap<GroupDto, GroupModel>(MemberList.None).ReverseMap();
            //CreateMap<OrganizationDto, OrganizationModel>(MemberList.None).ReverseMap();
            //CreateMap<RoleDto, RoleModel>(MemberList.None).ReverseMap();
            //CreateMap<PermissionDto, PermissionModel>(MemberList.None).ReverseMap();
            //CreateMap<ProductDto, ProductModel>(MemberList.None).ReverseMap();
            //CreateMap<UserGroupMappingDto, UserGroupMappingModel>(MemberList.None).ReverseMap();
            //CreateMap<GroupRoleMappingDto, GroupRoleMappingModel>(MemberList.None).ReverseMap();
            CreateMap<FilterCriteriaDto, FilterCriteriaModel>(MemberList.None).ReverseMap();
            CreateMap<PaginationDto, PaginationModel>(MemberList.None).ReverseMap();
            CreateMap<SortColumnDto, SortColumnModel>(MemberList.None).ReverseMap();
            CreateMap<FilterEnumTypeCriteriaDto, FilterEnumTypeCriteriaModel>(MemberList.None).ReverseMap();
            //CreateMap<GroupRolesDto, GroupRolesModel>(MemberList.None).ReverseMap();
            CreateMap<CID70251Dto, CID70523Model>(MemberList.None).ReverseMap();
            CreateMap<AdestraConfigurationDto, AdestraConfigurationModel>(MemberList.None).ReverseMap();
            CreateMap<AdestraWorkspaceDto, AdestraWorkspaceModel>(MemberList.None).ReverseMap();
            CreateMap<WPSettingDto, WPSettingModel>(MemberList.None).ReverseMap();
            CreateMap<LeadReprocessingDto, LeadReprocessingModel>(MemberList.None).ReverseMap();
            CreateMap<AdestraLeadsListHeaderDto, AdestraLeadsListHeaderModel>(MemberList.None).ReverseMap();
            CreateMap<AdestraListDto, AdestraListModel>(MemberList.None).ReverseMap();
            CreateMap<AdestraListResponseModel, AdestraLeadsListHeaderModel>(MemberList.None).ReverseMap();
            CreateMap<AdestraLeadsListItemDto, AdestraLeadsListItemModel>(MemberList.None).ReverseMap();
            CreateMap<AdestraEventDto, AdestraEventModel>(MemberList.None).ReverseMap();
            CreateMap<LeadsListCrawlerDto, LeadsListCrawlerModel>(MemberList.None).ReverseMap();
            CreateMap<ReprocessLeadsDto, ReprocessLeadsModel>(MemberList.None).ReverseMap();
            CreateMap<ConvertrPublisherFieldDto, ConvertrPublisherFieldModel>(MemberList.None).ReverseMap();
            CreateMap<LeadFileDownloadDto, LeadFileDownloadModel>(MemberList.None).ReverseMap();
            CreateMap<UploadedConvertrFilesDto, UploadedConvertrFilesModel>(MemberList.None).ReverseMap();
            CreateMap<UploadedConvertrFileRecordsDto, UploadedConvertrFileRecordsModel>(MemberList.None).ReverseMap();

            CreateMap<InvalidLeadsBatchJobLogDto, InvalidLeadsBatchJobLogModel>(MemberList.None).ReverseMap();
            CreateMap<PaginatedResultDto<InvalidLeadsBatchJobLogDto>, PaginatedResultModel<InvalidLeadsBatchJobLogModel>>(MemberList.None).ReverseMap();
            CreateMap<InvalidLeadDto, InvalidLeadModel>(MemberList.None).ReverseMap();
            CreateMap<PaginatedResultDto<InvalidLeadDto>, PaginatedResultModel<InvalidLeadModel>>(MemberList.None).ReverseMap();
            CreateMap<InvalidProcessorJobLeadDto, InvalidProcessorJobLeadModel>(MemberList.None).ReverseMap();
            CreateMap<PaginatedResultDto<InvalidProcessorJobLeadDto>, PaginatedResultModel<InvalidProcessorJobLeadModel>>(MemberList.None).ReverseMap();
            CreateMap<InvalidProcessorJobLeadDto, ProcessorJobLeadModel>(MemberList.None).ReverseMap();            
            CreateMap<PaginatedResultDto<InvalidProcessorJobLeadDto>, PaginatedResultModel<ProcessorJobLeadModel>>(MemberList.None).ReverseMap();
        }
    }
}
