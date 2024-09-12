using EFO.LD.Core.Enums;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Models
{
    public class UserModel : BaseTrackedModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string MobileNumber { get; set; }
        public UserProviderTypeEnum ProviderType { get; set; }
        public string ProviderTypeName { get; set; }
        public bool IsPasswordResetRequired { get; set; }
        public bool IsActive { get; set; }
        public bool IsLocked { get; set; }
    }

    public class UserItemResponseModel : BaseResponseModel<UserItemResponseDataModel>
    {
        public UserItemResponseModel()
        {
            Data = new UserItemResponseDataModel();
        }
    }
    public class UserItemResponseDataModel
    {
        public UserModel Items { get; set; }
        public bool Success { get; set; } = true;
    }

    public class LoggedOnUserResponseModel : BaseResponseModel<LoggedOnUserResponseDataModel>
    {
        public LoggedOnUserResponseModel()
        {
            Data = new LoggedOnUserResponseDataModel();
        }
    }
    public class LoggedOnUserResponseDataModel
    {
        public LoggedOnUserModel Items { get; set; }
        public bool Success { get; set; } = true;
    }

    public class UserListResponseModel : BaseResponseModel<UserListResponseDataModel>
    {
        public UserListResponseModel()
        {
            Data = new UserListResponseDataModel();
        }
    }
    public class UserListResponseDataModel
    {
        public IEnumerable<UserModel> Items { get; set; }
        public int Count { get; set; }
        public int TotalCount { get; set; }
        public bool Success { get; set; } = true;
    }

    public class SAI_UserItemResponseModel : BaseResponseModel<SAI_UserItemResponseDataModel>
    {
        public SAI_UserItemResponseModel()
        {
            Data = new SAI_UserItemResponseDataModel();
        }
    }
    public class SAI_UserItemResponseDataModel
    {
        public SAI_UserModel Items { get; set; }
        public bool Success { get; set; } = true;
    }

    public class SAI_SiteUrlListResponseModel : BaseResponseModel<SAI_SiteUrlListResponseDataModel>
    {
        public SAI_SiteUrlListResponseModel()
        {
            Data = new SAI_SiteUrlListResponseDataModel();
        }
    }
    public class SAI_SiteUrlListResponseDataModel
    {
        public IEnumerable<SAI_SiteUrlModel> Items { get; set; }
        public bool Success { get; set; } = true;
    }

    public class SAI_ProductResponseModel : BaseResponseModel<SAI_ProductResponseDataModel>
    {
        public SAI_ProductResponseModel()
        {
            Data = new SAI_ProductResponseDataModel();
        }
    }
    public class SAI_ProductResponseDataModel
    {
        public SAI_ProductModel Items { get; set; }
        public bool Success { get; set; } = true;
    }

    public class SAI_ProductListResponseModel : BaseResponseModel<SAI_ProductListResponseDataModel>
    {
        public SAI_ProductListResponseModel()
        {
            Data = new SAI_ProductListResponseDataModel();
        }
    }
    public class SAI_ProductListResponseDataModel
    {
        public IEnumerable<SAI_ProductModel> Items { get; set; }
        public bool Success { get; set; } = true;
    }
}
