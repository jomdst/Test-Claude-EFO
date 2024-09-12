using Amazon.Extensions.CognitoAuthentication;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Settings;
using EFO.LD.Gateways.Jumpcloud;
using EFO.LD.Lambda.Base;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using EFO.LD.Repositories.EntityFramework.Repositories;
using EFO.LD.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.API.Loaders
{
    public partial class Loader
    {
        private static void LoadServices(IServiceCollection services)
        {
            // Configuration
            services.AddSingleton<IContentHubSettings>((srv) =>
                ConfigurationFactory.GetConfig<ContentHubSettings>("ContentHubSettings")
            );

            services.AddSingleton<IEventBridgeSettings>((srv) =>
                ConfigurationFactory.GetConfig<EventBridgeSettings>("EventBridgeSettings")
            );

            services.AddSingleton<AuthServiceSettings>((srv) =>
              ConfigurationFactory.GetConfig<AuthServiceSettings>("AuthServiceSettings")
            );

            // Services
            //services.AddScoped<ICachingManager, CachingManager>();
            //services.AddScoped<ITokenManager, TokenManager>();
            //services.AddScoped<ICognitoManager, CognitoManager>();
            //services.AddScoped<IUserManager, UserManager>();
            //services.AddScoped<IGroupManager, GroupManager>();
            //services.AddScoped<IOrganizationManager, OrganizationManager>();
            //services.AddScoped<IRoleManager, RoleManager>();
            //services.AddScoped<IPermissionManager, PermissionManager>();
            //services.AddScoped<IProductManager, ProductManager>();
            //services.AddScoped<IClaimManager, ClaimManager>();
            //services.AddScoped<IEmailManager, EmailManager>();
            //services.AddScoped<IEventBridgePublisher, EventBridgePublisher>();

            // Repositories
            //services.AddScoped<IUserRepository, UserRepository>();
            //services.AddScoped<IGroupRepository, GroupRepository>();
            //services.AddScoped<IOrganizationRepository, OrganizationRepository>();
            //services.AddScoped<IRoleRepository, RoleRepository>();
            //services.AddScoped<IPermissionRepository, PermissionRepository>();
            //services.AddScoped<IProductRepository, ProductRepository>();
            //services.AddScoped<IUserGroupMappingRepository, UserGroupMappingRepository>();
            //services.AddScoped<IGroupRoleMappingRepository, GroupRoleMappingRepository>();
            //services.AddScoped<IUserOrganizationMappingRepository, UserOrganizationMappingRepository>();
            //services.AddScoped<IRolePermissionMappingRepository, RolePermissionMappingRepository>();
            
            //services.AddScoped<IJumpcloudGateway, JumpcloudGateway>();

            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
        }
    }
}
