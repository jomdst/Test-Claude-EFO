using EFO.LD.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFO.LD.Core.Interfaces
{
    public interface IAnalyticsProvider
    {
        string GetEmbedURL(string username, string dashboardId);       
        void GrantPermission(string username, string dashboardId);
        //void RegisterUser(UsersDto user);
        string GetUserARN(string username);
        void RevokePermission(string[] usernames, string dashboardId);
        void AddUsersToGroup(string[] usernames, string groupName);
        string GetGroup(string groupName);
        void CreateGroup(string groupName);
        void GrantGroupPermission(string groupname, string dashboardId);
        ContactRespoonseModel CreateContact(ContactRequestModel contactModel);

        ContactsModel GetContact(ContactRequestModel contactRequestModel);

        AuditLogModel SaveAuditLogs(AuditLogRequestModel auditLogModel);

        //void ProcessWhitePapers();
        //List<WhitePaperResult> ProcessWhitePapersById(int[] ids);
    }
}
