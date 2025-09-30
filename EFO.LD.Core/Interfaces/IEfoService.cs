using EFO.LD.Core.Dto;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.AutoUploadMockData;
using EFO.LD.Core.Models.Base;
using EFO.LD.Core.Models.Contact;
using EFO.LD.Core.Models.ConvertrLeadUpload;
using EFO.LD.Core.Models.ConvertrPublisher;
using EFO.LD.Core.Models.LeadDownloadedDetails;
using EFO.LD.Core.Models.SQS;
using EFO.LD.Core.Models.UploadedConvertr;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface IEfoService
    {
        Task<EFOSubmissionModel> GetEfoSubmission(GetEfoSubmissionRequestModel request);
        Task<BaseChangeTrackedResponseModel<EFOSubmissionDto>> UpsertSubmission(EFOSubmissionDto dto);
        Task<PaginatedResultModel<EFOSubmissionModel>> GetSubmissions(EfoSubmissionListRequestModel request);
        Task<PaginatedResultModel<EFOSubmissionModel>> GetEfoRecords(EfoRecordsListRequestModel request);
        Task<BaseChangeTrackedResponseModel<EFOSubmissionDto>> UpdateEfoConvertrUpload(UpdateEfoConvertrUpload dto);
        Task DeleteAll();

        Task<LeadFileTemplateModel> GetLeadFileTemplate(GetLeadFileTemplateRequestModel request);
        Task<BaseChangeTrackedResponseModel<LeadFileTemplateDto>> UpsertLeadFileTemplate(LeadFileTemplateDto dto);

        void PublishSQSMessage(string queueUrl, string payload, string title);

        JToken GetEntries(int sites, int timeInSeconds, int? campaignId);
        Task PublishSubmissionEntry(EFOSubmissionEntryModel submissionEntry);

        bool ProcessLead(int campaignId, int formId, string email);
        LeadFileTemplateModel ProcessLeadFileTemplate(int campaignId, int formId);
        Task<byte[]> ExportLeads(int campaignId, int formId, DateTime dateFrom, DateTime dateTo);

        BoolResponseModel UpdateEventBridgeRule(EventBridgeScheduleRequestModel request);

        List<int> GetFormIds(int cid);
        Task<PaginatedResultModel<EFOSubmissionModel>> GetRecordsByCampaignAndForm(EfoRecordsByCampaignAndFormIdRequestModel request);
        Task<PaginatedResultModel<EFOSubmissionModel>> updateCampaignForms(UpdateRecordsByCampaignAndFormIdRequestModel request);

        BoolResponseModel UpdateVisibilityTimeout(SQSVisibilityTimeoutRequestModel request);
        BoolResponseModel PurgeQueue(SQSPurgeQueueRequestModel request);
        Task PublishEfoEntry(EntryResultModel entry);

        WPSettingResponseModel CreateNewWPSetting(WPSettingModel request);
        WPSettingResponseModel GetLatestWpSettings();
        List<string> ReadQueueMessages(SQSReadQueueMessageRequestModel request);

        Task PublishWPSubmissionDLQ(EntryResultModel entry);

        string GetWhitepaperTitle(int campaignId, int whitepaperId, int siteId);

        BoolResponseModel AddLeadDownloadedDetail(LeadDownloadedRequestModel request);

        BoolResponseModel PublishUploadedConvertrFile(GenerateUploadedConvertrFileModel request);
        BoolResponseModel PublishConvertrLeadUpload(ConvertrLeadUploadModel request);
        BoolResponseModel PublishConvertrPublisher(PublisherModel request);

        BoolResponseModel AutoUploadMockData(AutoUploadMockDataRequestModel request);
    }
}
