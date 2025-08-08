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
using EFO.LD.Core.Enums;
using EFO.LD.Core.Models.UploadedConvertr;
using EFO.LD.Repositories.S3;
using Amazon.Runtime.Internal;
using System.Formats.Asn1;
using System.Globalization;
using CsvHelper.Configuration;
using CsvHelper;
using EFO.LD.Core.Models.ConvertrLeadUpload;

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
        LeadFileSettings _leadFileSettings;
        IS3Settings _s3Settings;
        IConvertrGateway _convertrGateway;
        IEfoService _efoService;
        IConvertrService _convertrService;
        IFileRepository _s3Repository;

        public PublisherHandler(
            EfoSettings efoSettings,
            LeadFileSettings leadFileSettings,
            IS3Settings s3Settings,
            IConvertrGateway convertrGateway,
            IEfoService efoService,
            IConvertrService convertrService,
            IFileRepository s3Repository)
        {
            _efoSettings = efoSettings;
            _leadFileSettings = leadFileSettings;
            _s3Settings = s3Settings;
            _convertrGateway = convertrGateway;
            _efoService = efoService;
            _convertrService = convertrService;
            _s3Repository = s3Repository;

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
            Stopwatch stopWatch = new Stopwatch();
            stopWatch.Start();

            Console.WriteLine($"Initializing Convertr Publisher.");

            int successfulLeadsCount = 0;
            int failedLeadsCount = 0;
            int totalLeadCount = 0;
            bool hasError = false;

            try
            {
                DateTime? dateFrom = null;
                DateTime? dateTo = null;

                PaginatedResultModel<EFOSubmissionModel> efoRecordsExtractedFile = null;

                var efoRecordsCustomFile = new List<string>();

                var message = JsonConvert.DeserializeObject<PublisherModel>(record.Body);

                if (message == null)
                {
                    var sqsMessage = JsonConvert.SerializeObject(record);
                    Console.WriteLine($"Error. Invalid message.  {sqsMessage}");
                    DeleteMessage(record.ReceiptHandle, message);
                    return Task.CompletedTask;
                }

                Console.WriteLine($"Params : {JsonConvert.SerializeObject(message)}");

                if (message.Tag == (int)TagEnum.Extracted)
                {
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

                    efoRecordsExtractedFile = GetLeadsForUpload(payload);
                }
                else
                {
                    // Custom file extract record in the file

                    var file = _s3Repository.DownloadFile(_s3Settings.LeadFilesDirectory, message.FileName).GetAwaiter().GetResult();
                    if (file != null && file.Length > 0)
                    {
                        using (MemoryStream stream = new MemoryStream(file))
                        using (var reader = new StreamReader(stream))
                        using (var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)))
                        {
                            var fileRecords = csv.GetRecords<dynamic>();
                            foreach (var fileRecord in fileRecords)
                            {
                                var rowRecord = new Dictionary<string, string>();

                                foreach (var kvp in fileRecord)
                                {
                                    Console.WriteLine($"{kvp.Key}: {kvp.Value}");
                                    rowRecord.Add(kvp.Key, kvp.Value);
                                }

                                efoRecordsCustomFile.Add(JsonConvert.SerializeObject(rowRecord));
                            }
                        }

                    }
                }

                // Create new file in UploadedConvertrFile

                var user = _convertrService.GetUserById(message.CreatedByUserId);

                var newFileDto = new UploadedConvertrFilesDto()
                {
                    FileName = message.FileName,
                    Label = null,
                    Tag = message.Tag,
                    CampaignId = message.CampaignId,
                    FormId = message.FormId,
                    UploadedStatus = (int)UploadedStatusEnum.Uploading,
                    TotalLeadsCount = efoRecordsExtractedFile != null && efoRecordsExtractedFile.Items.Any() ? efoRecordsExtractedFile.TotalCount : efoRecordsCustomFile.Count(),
                    SuccessfulLeadsCount = successfulLeadsCount,
                    SuccessfulLeadsFileName = null,
                    FailedLeadsCount = failedLeadsCount,
                    FailedLeadsFileName = null,
                    Email = user != null ? user.Email : null,
                    CreatedBy = message.CreatedByUserId,
                    UpdatedBy = message.CreatedByUserId
                };

                var newFile = _convertrService.AddConvertrFile(newFileDto);

                if (newFile == null)
                {
                    // send to DLQ
                    Console.WriteLine($"New convertr file - Failed to add. Filename[{message.FileName}] CID[{message.CampaignId}] FormId[{message.FormId}]");
                    _efoService.PublishSQSMessage(_efoSettings.ConvertrPublisherDLQ, JsonConvert.SerializeObject(record.Body), "Convertr Publisher DLQ");
                    DeleteMessage(record.ReceiptHandle, message);
                    return Task.CompletedTask;
                }
                else
                {
                    Console.WriteLine($"New convertr file - Successfully added. NewFileId[{newFile.Id}] Filename[{newFile.FileName}] CID[{newFile.CampaignId}] FormId[{newFile.FormId}]");
                }

                Console.WriteLine($"efoRecords with cid[{message.CampaignId}] formId[{message.FormId}] count: {(efoRecordsExtractedFile != null && efoRecordsExtractedFile.Items.Any() ? efoRecordsExtractedFile.TotalCount : efoRecordsCustomFile.Count())}");

                if (message.Tag == (int)TagEnum.Extracted)
                {
                    foreach (var item in efoRecordsExtractedFile.Items)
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
                                Console.WriteLine($"Extracted File - No merged details for record {item.Id}, campaignId[{item.CampaignId}], formID[{item.FormId}]");
                                continue;
                            }

                            var sqsPayload = new ConvertrLeadUploadModel()
                            {
                                UploadedConvertrFileId = newFile.Id,
                                Email = item.Email,
                                CampaignId = item.CampaignId,
                                FormId = item.FormId,
                                CreatedByUserId = message.CreatedByUserId,
                                Tag = (int)TagEnum.Extracted,
                                ExtractedLead = item, 
                                UploadedByEmail = user != null ? user.Email : null
                            };

                            // send to convertr lead upload queue extracted file lead

                            _efoService.PublishSQSMessage(_efoSettings.ConvertrLeadUploadQueue, JsonConvert.SerializeObject(sqsPayload), $"Convertr Publisher - Extracted File Upload");

                            Console.WriteLine($"Successfully published to Convertr lead upload -  CID[{message.CampaignId}] FormId[{message.FormId}] Email[{item.Email}]");

                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Extracted File - Convertr Upload Lead Error CID[{message.CampaignId}] FormId[{message.FormId}] Email[{item.Email}]- {ex.Message.ToString()}");

                            Console.WriteLine($"Send to DLQ - CID[{message.CampaignId}] FormId[{message.FormId}] Email[{item.Email}]");
                            // Send to DLQ
                            _efoService.PublishSQSMessage(_efoSettings.ConvertrPublisherDLQ, JsonConvert.SerializeObject(record.Body), "Convertr Publisher DLQ - Extracted File Lead Failed");

                            hasError = true;

                            continue;
                        }

                        totalLeadCount++;
                        Console.WriteLine($"Extracted File - UploadedConvertrFileId[{item.Id}], CID[{item.CampaignId}], FormId[{item.FormId}], totalLeadCount:[{totalLeadCount}]");
                    }
                }
                else
                {
                    foreach (var item in efoRecordsCustomFile)
                    {
                        var kvpRecord = JsonConvert.DeserializeObject<Dictionary<string, string>>(item);

                        kvpRecord.TryGetValue("email", out string emailValue);

                        try
                        {
                            var sqsPayload = new ConvertrLeadUploadModel()
                            {
                                UploadedConvertrFileId = newFile.Id,
                                CampaignId = newFile.CampaignId,
                                FormId = newFile.FormId,
                                Email = emailValue.ToString(),
                                CreatedByUserId = message.CreatedByUserId,
                                Tag = (int)TagEnum.CustomFile,
                                CustomLead = item,
                                UploadedByEmail = user != null ? user.Email : null
                            };

                            // send to convertr lead upload queue custom file lead

                            _efoService.PublishSQSMessage(_efoSettings.ConvertrLeadUploadQueue, JsonConvert.SerializeObject(sqsPayload), $"Convertr Publisher - Custom File Upload");

                            Console.WriteLine($"Successfully published to Convertr lead upload -  CID[{newFile.CampaignId}] FormId[{newFile.FormId}] Email[{emailValue.ToString()}]");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Extracted File - Convertr Upload Lead Error CID[{message.CampaignId}] FormId[{message.FormId}] Email[{emailValue.ToString()}]- {ex.Message.ToString()}");

                            Console.WriteLine($"Send to DLQ - CID[{newFile.CampaignId}] FormId[{newFile.FormId}] Email[{emailValue.ToString()}]");
                            // Send to DLQ
                            _efoService.PublishSQSMessage(_efoSettings.ConvertrPublisherDLQ, JsonConvert.SerializeObject(record.Body), "Convertr Publisher DLQ - Custom File Lead Failed");

                            hasError = true;

                            continue;
                        }

                        totalLeadCount++;
                        Console.WriteLine($"Custom File - UploadedConvertrFileId[{newFile.Id}], CID[{newFile.CampaignId}], FormId[{newFile.FormId}], totalLeadCount:[{totalLeadCount}]");
                    }
                }

                if (hasError)
                {
                    newFile.UploadedStatus = (int)UploadedStatusEnum.Error;
                }
                
                newFile.SuccessfulLeadsCount = successfulLeadsCount;
                newFile.FailedLeadsCount = failedLeadsCount;

                // update UploadedConvertrFile
                var updatedFile = _convertrService.UpdateConvertrFile(newFile);

                if (updatedFile == null)
                {
                    Console.WriteLine($"Updated file - failed to updated - NewFileId[{newFile.Id}] FileName[{newFile.FileName}] CID[{newFile.CampaignId}] FormId[{newFile.FormId}]");
                }
                else
                {
                    Console.WriteLine($"Successfully updated file - failed to updated - NewFileId[{newFile.Id}] FileName[{newFile.FileName}] CID[{newFile.CampaignId}] FormId[{newFile.FormId}] TotalLeadsCount[{newFile.TotalLeadsCount}] SuccessLeadsCount[{newFile.SuccessfulLeadsCount}] FailedLeadsCount[{newFile.FailedLeadsCount}]");
                }

                // Send Queue for Process of Successful Leads and Failed Leads

                //if (newFile.SuccessfulLeadsCount > 0)
                //{
                //    var successGeneratedFile = new GenerateUploadedConvertrFileModel()
                //    {
                //        UploadedFileId = newFile.Id,
                //        RecordStatus = (int)RecordStatusEnum.Success
                //    };

                //    _efoService.PublishSQSMessage(_leadFileSettings.UploadedConvertFileQueue, JsonConvert.SerializeObject(successGeneratedFile), $"Generated successful lead CID[{message.CampaignId}] FormId[{message.FormId}]");
                //}

                //if (newFile.FailedLeadsCount > 0)
                //{
                //    var failedGeneratedFile = new GenerateUploadedConvertrFileModel()
                //    {
                //        UploadedFileId = newFile.Id,
                //        RecordStatus = (int)RecordStatusEnum.Failed
                //    };

                //    _efoService.PublishSQSMessage(_leadFileSettings.UploadedConvertFileQueue, JsonConvert.SerializeObject(failedGeneratedFile), $"Generated failed lead CID[{message.CampaignId}] FormId[{message.FormId}]");
                //}

                DeleteMessage(record.ReceiptHandle, message);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Convertr Publisher - Error: {ex.Message} StackTrace: {ex.StackTrace} Source: {ex.Source}");

                // Send to DLQ
                _efoService.PublishSQSMessage(_efoSettings.ConvertrPublisherDLQ, JsonConvert.SerializeObject(record.Body), "Convertr Publisher DLQ");

                DeleteMessage(record.ReceiptHandle, JsonConvert.DeserializeObject<PublisherModel>(record.Body));
            }

            stopWatch.Stop();

            TimeSpan ts = stopWatch.Elapsed;

            // Format and display the TimeSpan value
            string elapsedTime = string.Format("{0:00}:{1:00}:{2:00}.{3:00}", ts.Hours, ts.Minutes, ts.Seconds, ts.Milliseconds / 10);

            Console.WriteLine($"Done processing convertr publisher - {elapsedTime}");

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

        private Dictionary<string, string> ParseCustomFileJson(int campaignId, int formId, Dictionary<string, string> record)
        {
            ConvertrPublisherFieldDto convertrCampaignFields = null;

            var leadsToUploadDictionary = new Dictionary<string, string>();

            if (record == null)
            {
                Console.WriteLine($"Failed to deserialize details for efo record. CID[{campaignId}] FormId[{formId}] {record}");
                return new Dictionary<string, string>();
            }

            // Get the fields in db
            convertrCampaignFields = _convertrService.GetConvertrFields(campaignId, formId);

            if (convertrCampaignFields != null)
            {
                var fields = JsonConvert.DeserializeObject<List<string>>(convertrCampaignFields.FormFields);

                fields.ForEach(x =>
                {
                    var fieldNameArray = x.Split('[');
                    var fieldname = fieldNameArray[1].TrimEnd(']');

                    if (record.ContainsKey(fieldname))
                    {
                        leadsToUploadDictionary.Add(x, record[fieldname]);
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
