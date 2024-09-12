using Amazon.CognitoIdentityProvider.Model;
using EFO.LD.Core.Enums;
using EFO.LD.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface ICognitoManager
    {
        AuthModel AuthenticateUser(LoginModel loginModel, out CognitoUserAuthStateEnum state);
        SignUpResponse CreateCognitoUser(LoginModel loginModel);
        string GetUserNameFromEmail(string email);
        void SetCognitoPassword(string userGuid, string newPassword);
        string GetJumpCloudUserNameFromEmail(string email);
        UserType GetJumpCloudUserDetailsByUserName(string userName);
        AuthModel JumpCloudAuthenticateUser(LoginModel loginModel, out CognitoUserAuthStateEnum state);
    }
}
