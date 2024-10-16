
using AutoMapper;
using EFO.LD.Core.ContentHub;
using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFO.LD.Core.Interfaces;

namespace EFO.LD.Core.Transformation
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            // DTO to Model
            CreateMap<EFOSubmissionDto, EFOSubmissionModel>(MemberList.None).ReverseMap();
            CreateMap<LeadFileTemplateDto, LeadFileTemplateModel>(MemberList.None).ReverseMap();            
            //CreateMap<CompanyDto, CompanyModel>(MemberList.None).ReverseMap();
            //CreateMap<FormDto, FormModel>(MemberList.None).ReverseMap();
            //CreateMap<UserDto, UserModel>(MemberList.None).ReverseMap();
            //CreateMap<GroupDto, GroupModel>(MemberList.None).ReverseMap();
            //CreateMap<OrganizationDto, OrganizationModel>(MemberList.None).ReverseMap();
            //CreateMap<RoleDto, RoleModel>(MemberList.None).ReverseMap();
            //CreateMap<PermissionDto, PermissionModel>(MemberList.None).ReverseMap();
            //CreateMap<ProductDto, ProductModel>(MemberList.None).ReverseMap();
            //CreateMap<UserGroupMappingDto, UserGroupMappingModel>(MemberList.None).ReverseMap();
            //CreateMap<GroupRoleMappingDto, GroupRoleMappingModel>(MemberList.None).ReverseMap();
            //CreateMap<FilterCriteriaDto, FilterCriteriaModel>(MemberList.None).ReverseMap();
            //CreateMap<PaginationDto, PaginationModel>(MemberList.None).ReverseMap();
            //CreateMap<SortColumnDto, SortColumnModel>(MemberList.None).ReverseMap();
            //CreateMap<FilterEnumTypeCriteriaDto, FilterEnumTypeCriteriaModel>(MemberList.None).ReverseMap();
            //CreateMap<GroupRolesDto, GroupRolesModel>(MemberList.None).ReverseMap();
            //CreateMap<SAI_UserDto, SAI_UserModel>(MemberList.None).ReverseMap();
            //CreateMap<SAI_SiteUrlDto, SAI_SiteUrlModel>(MemberList.None).ReverseMap();
            //CreateMap<SAI_ProductDto, SAI_ProductModel>(MemberList.None).ReverseMap();
            //CreateMap<SAI_MemberPressMembershipDto, SAI_MemberPressMembershipModel>(MemberList.None).ReverseMap();
            //CreateMap<SAI_MemberPressMemberDto, SAI_MemberPressMemberModel>(MemberList.None).ReverseMap();
        }
    }
}
