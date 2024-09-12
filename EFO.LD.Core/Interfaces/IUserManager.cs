using EFO.LD.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface IUserManager
    {
        UserItemResponseModel GetUserById(long userId);
        LoggedOnUserResponseModel GetUserByEmail(string email, string userToken);
        UserItemResponseModel CreateUser(CreateUserRequestModel request);
        AuthModel UserLogin(LoginModel request);
        UserGroupMappingItemResponseModel GetUserGroupMappingById(long id);
        UserGroupMappingListResponseModel GetUserListUserGroupMappingByUserId(long userId);
        UserGroupMappingItemResponseModel CreateUserGroupMapping(CreateUserGroupMappingRequestModel request);
        LoggedOnUserResponseModel GetLoggedOnUserUsingToken(string userToken);
        BoolResponseModel ChangePassword(ChangePasswordRequestModel request);
        UserListResponseModel GetUserList(GetUserListRequestModel request);
        AuthModel AuthenticateIntegration(string body);
        UserItemResponseModel CreateIntegratedUser(CreateIntegratedUserRequestModel request);
        BoolResponseModel SetPassword(SetPasswordRequestModel request);
        BoolResponseModel ResetPassword(ResetPasswordRequestModel model);
        StringResponseModel GetJumpCloudUserNameFromEmail(string email);
        AuthModel JumpcloudLoggedInToken(JumpcloudLoggedInToken request);

    }
}
