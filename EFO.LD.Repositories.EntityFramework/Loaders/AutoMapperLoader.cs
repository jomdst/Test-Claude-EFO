using AutoMapper;
using AutoMapper.Configuration;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Models;
using EFO.LD.Entites;
using EFO.LD.Repositories.EntityFramework.Entities;

namespace EFO.LD.Repositories.EntityFramework.Loaders
{
    public class AutoMapperLoader
    {
        public static IMapper Load()
        {
            var config = new MapperConfigurationExpression();

            // DTO to Model
            config.CreateMap<UserDto, UserModel>(MemberList.None).ReverseMap();
            config.CreateMap<GroupDto, GroupModel>(MemberList.None).ReverseMap();
            config.CreateMap<OrganizationDto, OrganizationModel>(MemberList.None).ReverseMap();
            config.CreateMap<PermissionDto, PermissionModel>(MemberList.None).ReverseMap();

            // Entity to DTO
            config.CreateMap<User, UserDto>(MemberList.None).ReverseMap();
            config.CreateMap<Group, GroupDto>(MemberList.None).ReverseMap();
            config.CreateMap<UserGroupMapping, UserGroupMappingDto>(MemberList.None).ReverseMap();
            config.CreateMap<Organization, OrganizationDto>(MemberList.None).ReverseMap();
            config.CreateMap<Role, RoleDto>(MemberList.None).ReverseMap();
            config.CreateMap<Permission, PermissionDto>(MemberList.None).ReverseMap();
            config.CreateMap<Product, ProductDto>(MemberList.None).ReverseMap();
            config.CreateMap<GroupRoleMapping, GroupRoleMappingDto>(MemberList.None).ReverseMap();
            config.CreateMap<RolePermissionMapping, RolePermissionMappingDto>(MemberList.None).ReverseMap();
            config.CreateMap<UserOrganizationMapping, UserOrganizationMappingDto>(MemberList.None).ReverseMap();
            config.CreateMap<SAI_User, SAI_UserDto>(MemberList.None).ReverseMap();
            config.CreateMap<SAI_SiteUrl, SAI_SiteUrlDto>(MemberList.None).ReverseMap();
            config.CreateMap<SAI_Product, SAI_ProductDto>(MemberList.None).ReverseMap();
            config.CreateMap<SAI_MemberPressMembership, SAI_MemberPressMembershipDto>(MemberList.None).ReverseMap();
            config.CreateMap<SAI_MemberPressMember, SAI_MemberPressMemberDto>(MemberList.None).ReverseMap();

            var mapperConfig = new MapperConfiguration(config);
            mapperConfig.AssertConfigurationIsValid();

            return new Mapper(mapperConfig);
        }
    }
}
