using Amazon;
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using Amazon.S3;
using Amazon.SQS;
using Amazon.SQS.Model;
using AutoMapper;
using DSG.Analaytics.Gateways.WordPress;
using EFO.LD.Core.Constants;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Adestra;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Gateways.Adestra;
using EFO.LD.Lambda.Base;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using EFO.LD.Repositories.EntityFramework.Repositories;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Newtonsoft.Json.Converters;
using PostmarkDotNet.Model;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Amazon.Lambda.SQSEvents.SQSEvent;
using EFO.LD.Core.Models.ReprocessLeads;
using EFO.LD.Gateways.Convertr;
using Newtonsoft.Json.Linq;
using EFO.LD.Core.Models.Convertr;
using EFO.LD.Core.Models.ConvertrPublisher;
using Polly;
using EFO.LD.Core.Extensions;
using EFO.LD.Service;
using EFO.LD.Core.Models.Base;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Microsoft.AspNetCore.Http;
using EFO.LD.Repositories.DynamoDB;

namespace EFO.LD.Handlers.ConvertrPublisher
{
    public interface IPublisherHandler : IHandler
    {
        Task Handle(SQSMessage record, ILambdaContext context, Func<string, string> resetAlarm);
    }

    public class PublisherHandler : IPublisherHandler
    {
        AmazonSQSClient _client;

        EfoSettings _efoSettings;
        IConvertrGateway _convertrGateway;
        IEfoService _efoService;
        IConvertrService _convertrService;

        public PublisherHandler(
            EfoSettings efoSettings,
            IConvertrGateway convertrGateway,
            IEfoService efoService,
            IConvertrService convertrService)
        {
            _efoSettings = efoSettings;
            _convertrGateway = convertrGateway;
            _efoService = efoService;
            _convertrService = convertrService;

            var region = RegionEndpoint.GetBySystemName(_efoSettings.AWSRegion);

            if (!string.IsNullOrWhiteSpace(_efoSettings.AccessKey) && !string.IsNullOrWhiteSpace(_efoSettings.SecretKey) && !string.IsNullOrEmpty(_efoSettings.SessionToken))
            {
                _client = new AmazonSQSClient(_efoSettings.AccessKey, _efoSettings.SecretKey, _efoSettings.SessionToken, region);
            }
            else
            {
                _client = new AmazonSQSClient(region);
            }
        }

        public Task Handle(SQSMessage record, ILambdaContext context, Func<string, string> resetAlarm)
        {
            try
            {
                DateTime? dateFrom = null;
                DateTime? dateTo = null;

                var message = JsonConvert.DeserializeObject<PublisherModel>(record.Body);

                if (message == null)
                {
                    var sqsMessage = JsonConvert.SerializeObject(record);
                    Console.WriteLine($"Error. Invalid message.  {sqsMessage}");
                    DeleteMessage(record.ReceiptHandle, message);
                    return Task.CompletedTask;
                }

                Console.WriteLine($"Params : {JsonConvert.SerializeObject(message)}");

                var extract = message.FileName.Split("_");

                var dates = extract[2]?.Split("-");

                if (dates.Length > 0)
                {
                    dateFrom = DateTime.ParseExact(dates[0], "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture);
                    dateTo = DateTime.ParseExact(dates[1], "yyyyMMdd", System.Globalization.CultureInfo.InvariantCulture).AddHours(23).AddMinutes(59);
                }

                var payload = new EfoRecordsListRequestModel()
                { 
                    CampaignId = message.CampaignId,
                    FormId = message.FormId,
                    IsUploadedToConvertr = false,
                    DateFrom = dateFrom,
                    DateTo = dateTo
                };

                var efoRecords = GetLeadsForUpload(payload);

                Console.WriteLine($"efoRecords with cid[{message.CampaignId}] formId[{message.FormId}] count: {efoRecords.TotalCount}");

                foreach (var item in efoRecords.Items)
                {
                    try
                    {
                        //If formId is not 0, then only process records with the formId 
                        if (message.FormId != 0)
                        {
                            if (item.FormId != message.FormId)
                                continue;
                        }

                        if (string.IsNullOrWhiteSpace(item.MergedDetailsJson))
                        {
                            Console.WriteLine($"No merged details for record {item.Id}, campaignId[{item.CampaignId}], formID[{item.FormId}]");
                            continue;
                        }

                        var leadsToUpload = ParseMergedDetailsJson(item);

                        if (!leadsToUpload.Any())
                        {
                            Console.WriteLine($"No leads to upload for record {item.Id}, campaignId[{item.CampaignId}], formID[{item.FormId}]");
                            continue;
                        }

                        var result = _convertrGateway.UploadLead(leadsToUpload, item.CampaignId, item.FormId, item.Email);

                        if (result.Code != 201)
                        {
                            Console.WriteLine($"Failed to upload leads to convertr. campaignid[{item.CampaignId}], formId[{item.FormId}], email[{item.Email}]");
                            Console.WriteLine($"Message: {result.Message}. Data : {JsonConvert.SerializeObject(result.Data)}");

                            this.UpdateEFORecord(item.CampaignId, item.FormId, item.Email, $"{result.Message}.  Data : {JsonConvert.SerializeObject(result.Data)}", false);
                        
                        }

                        Console.WriteLine($"Success Uploaded leads to convertr. campaignid[{item.CampaignId}], formId[{item.FormId}], Email[{item.Email}]");

                        this.UpdateEFORecord(item.CampaignId, item.FormId, item.Email, "Success", true);

                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Convertr Upload Lead Error CID[{message.CampaignId}] FormId[{message.FormId}] Email[{item.Email}]- {ex.Message.ToString()}");
                        continue;
                    }
                }

                DeleteMessage(record.ReceiptHandle, message);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Convertr Publisher - Error: {ex.Message} StackTrace: {ex.StackTrace} Source: {ex.Source}");

                // Send to DLQ
                _efoService.PublishSQSMessage(_efoSettings.ConvertrPublisherDLQ, JsonConvert.SerializeObject(record.Body), "Convertr Publisher DLQ");

                DeleteMessage(record.ReceiptHandle, JsonConvert.DeserializeObject<PublisherModel>(record.Body));
            }

            return Task.CompletedTask;
        }

        private Dictionary<string, string> ParseMergedDetailsJson(EFOSubmissionModel item)
        {
            ConvertrPublisherFieldDto convertrCampaignFields = null;

            var leadsToUploadDictionary = new Dictionary<string, string>();

            var efoLeadsDictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(item.MergedDetailsJson);

            if (efoLeadsDictionary == null)
            {
                Console.WriteLine($"Failed to deserialize details for efo record {item.Id}, campaignId[{item.CampaignId}], formID[{item.FormId}]");
                return new Dictionary<string, string>();
            }

            // Get the fields in db
            convertrCampaignFields = _convertrService.GetConvertrFields(item.CampaignId, item.FormId);

            if (convertrCampaignFields != null)
            {
                var fields = JsonConvert.DeserializeObject<List<string>>(convertrCampaignFields.FormFields);

                fields.ForEach(x =>
                {
                    var fieldNameArray = x.Split('[');
                    var fieldname = fieldNameArray[1].TrimEnd(']');

                    if (efoLeadsDictionary.ContainsKey(fieldname))
                    {
                        leadsToUploadDictionary.Add(x, efoLeadsDictionary[fieldname]);
                    }
                });
            }

            return leadsToUploadDictionary;
        }

        private PaginatedResultModel<EFOSubmissionModel> GetLeadsForUpload(EfoRecordsListRequestModel request)
        {

            PaginatedResultModel<EFOSubmissionModel> getEFORecords = null;

            getEFORecords = _efoService.GetEfoRecords(request).GetAwaiter().GetResult();

            if (getEFORecords.Items.Any())
            {
                Console.WriteLine($"Successful Get EFO Record - CID:{request.CampaignId} FormID: {request.FormId}");
            }
            else
            {
                Console.WriteLine($"Failed to Get EFO Record - CID:{request.CampaignId} FormID: {request.FormId}");
            }

            return getEFORecords;
        }

        private void UpdateEFORecord(int campaignId, int formId, string email, string remarks, bool success)
        {
            var payload = new UpdateEfoConvertrUpload
            {
                IsUploadedToConvertr = success,
                CampaignId = campaignId,
                Email = email,
                FormId = formId,
                Remarks = remarks
            };

            var updateEFORecord = _efoService.UpdateEfoConvertrUpload(payload).GetAwaiter().GetResult();

            if (updateEFORecord != null && updateEFORecord.Data != null && !updateEFORecord.HasErrors)
            {
                Console.WriteLine($"Successful Updated EFO Record - Email: {updateEFORecord.Data.Email} CID:{updateEFORecord.Data.CampaignId} FormID: {updateEFORecord.Data.FormId}");
            }
            else
            {
                Console.WriteLine($"Failed to Updated EFO Record - Email: {email} CID:{campaignId} FormID: {formId}");
            }
        }

        private void DeleteMessage(string receiptHandle, PublisherModel? message)
        {
            Console.WriteLine($"Deleting message with cid[{message?.CampaignId}] formId[{message?.FormId}]");

            DeleteMessageRequest request = new DeleteMessageRequest();

            _client.DeleteMessageAsync(new DeleteMessageRequest
            {
                QueueUrl = _efoSettings.ConvertrPublisherQueue,
                ReceiptHandle = receiptHandle
            });

            Console.WriteLine($"Deleted message with cid[{message?.CampaignId}] formId[{message?.FormId}]");
        }
    }
}
