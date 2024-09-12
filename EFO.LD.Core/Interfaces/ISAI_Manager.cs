using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Hivebrite;
using EFO.LD.Core.Models.Memberpress;
using EFO.LD.Core.Models.Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface ISAI_Manager
    {
        SAI_UserItemResponseModel GetUserEmail(string email);
        SAI_UserItemResponseModel CreateUser(SAI_UserModel request);
        SAI_UserItemResponseModel UpdateUser(SAI_UserModel request);
        SAI_SiteUrlListResponseModel GetAllSiteUrls();
        SAI_ProductResponseModel CreateProduct(SAI_ProductModel request);
        SAI_ProductListResponseModel GetAllProducts();
        BoolResponseModel CreateWebhook(CreateWebhookRequestModel request);
        HivebriteUserResponseModel AddHivebriteUser(HivebriteUserRequestModel request);
        IEnumerable<HivebriteCoeGroupResponseModel> AddUserToDefaultCoeGroup(HivebriteCoeGroupRequestModel request);
        BoolResponseModel DeleteHivebriteUser(long hivebriteUserId);
        HivebriteUserResponseModel UpdateHivebriteUser(HivebriteUpdateUserRequestModel request);
        BoolResponseModel CreateStripeSubscription(StripeSubscriptionRequestModel request);
        BoolResponseModel VipMemberEventHandler(MemberPressMemberModel request);
        BoolResponseModel ExecutiveMemberEventHandler(MemberPressMemberModel request);
        BoolResponseModel CreateMembership(MemberPressMembershipRequestModel request);
        BoolResponseModel UpdateMembership(MemberPressMembershipRequestModel request);
        BoolResponseModel FailedTransactionEventHandler(FailedTransactionModel request);
        BoolResponseModel AddMembershipToMember(AddMembershipRequestModel request);
    }
}
