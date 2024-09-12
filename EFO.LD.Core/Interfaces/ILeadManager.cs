using EFO.LD.Core.ContentHub;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Base;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace EFO.LD.Core.Interfaces
{
    public interface ILeadManager
    {
        PaginatedResultModel<Company> GetCompanies(ContentHubListRequestModel request);
        PaginatedResultModel<Campaign> GetCampaigns(ContentHubListRequestModel request);
        Campaign GetCampaignById(int campaignId);
        Campaign UpdateCampaignFromConvertr(int campaignId);
        WhitePaperHeaderModel GetWhitePaperHeaderById(int whitePaperId);
        PaginatedResultModel<WhitePaperListingModel> GetWhitePapers(ContentHubListRequestModel request);
        string ProcessWhitePapersByCid(WhitePaperRequestModel request);
        string ProcessWhitePapersByCidDistributed(WhitePaperRequestModel request);
        string GetWhitePaperDownloadUrl(int campaignId, int whitepaperId, string filename, string extension, string contentType);
        void SubmitForm(AuditLogRequestModel auditLogModel);
        void ProcessWhitePapersByCampaign(CampaignModel campaign, Dictionary<string, string> authHeader);
        List<DeletedWpModel> DeleteWhitePapersByCid(int campaignId, List<int> sites);
        bool ProcessIndividualWhitePaper(WhitePaperModel whitePaper, Dictionary<string, string> authHeaders, Func<string, string> resetAlarm = null);       
        void ProcessLandingPageScript(LandingPageRequestModel request);
        WhitePaperFile GetWhitePaperFile(ContentHubListRequestModel request, Dictionary<string, string> authHeaders);

        public List<FormField> GetConvertrFormFields(int landingPageId);
        public List<FormField> GetConvertrFormFields(int siteId, int campaignId, int whitePaperId, int landingPageId);
        public BaseChangeTrackedResponseModel<FormDto> GenerateDDGUrl(ContentHubFormCreateRequestModel requestModel);
        public LandingPageTroubleshootResponse Troubleshoot(ContentHubFormCreateRequestModel requestModel);
    }
}
