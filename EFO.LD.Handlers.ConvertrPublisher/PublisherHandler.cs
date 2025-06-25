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

                            var leadsToUpload = ParseMergedDetailsJson(item);

                            var newFileRecordDto = new UploadedConvertrFileRecordsDto()
                            {
                                UploadedConvertrFileId = newFile.Id,
                                CampaignId = newFile.CampaignId,
                                FormId = newFile.FormId,
                                Email = item.Email,
                                JsonResult = JsonConvert.SerializeObject(leadsToUpload),
                                CreatedBy = message.CreatedByUserId,
                                UpdatedBy = message.CreatedByUserId
                            };

                            if (leadsToUpload.Any())
                            {
                                Console.WriteLine($"Extracted File - Leads to upload for record {item.Id} - CID[{item.CampaignId}] FormId[{item.FormId}] Email[{item.Email}]");

                                var result = _convertrGateway.UploadLead(leadsToUpload, item.CampaignId, item.FormId, item.Email);

                                if (result != null && result.Code != 201)
                                {
                                    Console.WriteLine($"Extracted File - Failed to upload leads to convertr. campaignid[{item.CampaignId}], formId[{item.FormId}], email[{item.Email}]");
                                    Console.WriteLine($"Extracted File - Message: {result.Message}. Data : {JsonConvert.SerializeObject(result.Data)}");

                                    List<ConvertrErrorResponseModel> errors = JsonConvert.DeserializeObject<List<ConvertrErrorResponseModel>>(result.Data.ToString());

                                    var errorRemarks = string.Join(", ", errors.Select(e => $"FieldName: {e.FieldName}, Message: {e.Message}" + (string.IsNullOrEmpty(e.AvailableValues) ? "" : $", AvailableValues: {e.AvailableValues}")));

                                    // Save db for UploadedConvertrFileRecord for Failed Record
                                    newFileRecordDto.RecordStatus = (int)RecordStatusEnum.Failed;
                                    newFileRecordDto.Remarks = errorRemarks;

                                    this.UpdateEFORecord(item.CampaignId, item.FormId, item.Email, $"{result.Message}.  Data : {JsonConvert.SerializeObject(result.Data)}", false);

                                    failedLeadsCount++;
                                    Console.WriteLine($"Extracted File - Failed count: {failedLeadsCount}");
                                }
                                else
                                {
                                    Console.WriteLine($"Extracted File - Success Uploaded leads to convertr. CID[{item.CampaignId}] FormId[{item.FormId}] Email[{item.Email}]");

                                    // Save db for UploadedConvertrFileRecord for Success Record
                                    newFileRecordDto.RecordStatus = (int)RecordStatusEnum.Success;
                                    newFileRecordDto.Remarks = result.Message.ToString();

                                    this.UpdateEFORecord(item.CampaignId, item.FormId, item.Email, "Success", true);

                                    successfulLeadsCount++;
                                    Console.WriteLine($"Extracted File - Successfully count: {failedLeadsCount}");
                                }

                                var newFileRecord = _convertrService.AddConvertrFileRecord(newFileRecordDto);

                                if (newFileRecord == null)
                                {
                                    Console.WriteLine($"Extracted File - New file record. Failed to add - CID[{item.CampaignId}] FormId[{item.FormId}] Email[{item.Email}]");
                                    continue;
                                }
                                else
                                {
                                    Console.WriteLine($"Extracted File - New file record. Successfully added - FileRecord[{newFileRecord.Id}] CID[{newFileRecord.CampaignId}] FormId[{newFileRecord.FormId}] Email[{newFileRecord.Email}]");
                                }
                            }
                            else
                            {
                                Console.WriteLine($"Extracted File - No leads to upload for record {item.Id} - CID[{item.CampaignId}] FormId[{item.FormId}] Email[{item.Email}]");
                                continue;
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Extracted File - Convertr Upload Lead Error CID[{message.CampaignId}] FormId[{message.FormId}] Email[{item.Email}]- {ex.Message.ToString()}");
                            continue;
                        }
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
                            if (kvpRecord == null)
                            {
                                Console.WriteLine($"Custom File - No merged details for record - CID[{message.CampaignId}], FormID[{message.FormId}] Email[{emailValue.ToString()}]");
                                continue;
                            }

                            var leadsToUpload = ParseCustomFileJson(message.CampaignId, message.FormId, kvpRecord);

                            var newFileRecordDto = new UploadedConvertrFileRecordsDto()
                            {
                                UploadedConvertrFileId = newFile.Id,
                                CampaignId = newFile.CampaignId,
                                FormId = newFile.FormId,
                                Email = emailValue.ToString(),
                                JsonResult = JsonConvert.SerializeObject(leadsToUpload),
                                CreatedBy = message.CreatedByUserId,
                                UpdatedBy = message.CreatedByUserId
                            };

                            if (leadsToUpload.Any())
                            {
                                Console.WriteLine($"Custom File - Leads to upload for record - CID[{message.CampaignId}] FormId[{message.FormId}] Email[{emailValue.ToString()}]");

                                var result = _convertrGateway.UploadLead(leadsToUpload, message.CampaignId, message.FormId, emailValue.ToString());

                                if (result != null && result.Code != 201)
                                {
                                    Console.WriteLine($"Custom File - Failed to upload leads to convertr. campaignid[{message.CampaignId}], formId[{message.FormId}], email[{emailValue.ToString()}]");
                                    Console.WriteLine($"Custom File - Message: {result.Message}. Data : {JsonConvert.SerializeObject(result.Data)}");

                                    List<ConvertrErrorResponseModel> errors = JsonConvert.DeserializeObject<List<ConvertrErrorResponseModel>>(result.Data.ToString());

                                    var errorRemarks = string.Join(", ", errors.Select(e => $"FieldName: {e.FieldName}, Message: {e.Message}" + (string.IsNullOrEmpty(e.AvailableValues) ? "" : $", AvailableValues: {e.AvailableValues}")));

                                    // Save db for UploadedConvertrFileRecord for Failed Record
                                    newFileRecordDto.RecordStatus = (int)RecordStatusEnum.Failed;
                                    newFileRecordDto.Remarks = errorRemarks;

                                    failedLeadsCount++;
                                    Console.WriteLine($"Custom File - Failed count: {failedLeadsCount}");
                                }
                                else
                                {
                                    Console.WriteLine($"Custom File - Success Uploaded leads to convertr. CID[{message.CampaignId}] FormId[{message.FormId}] Email[{emailValue.ToString()}]");

                                    // Save db for UploadedConvertrFileRecord for Success Record
                                    newFileRecordDto.RecordStatus = (int)RecordStatusEnum.Success;
                                    newFileRecordDto.Remarks = result.Message.ToString();

                                    successfulLeadsCount++;
                                    Console.WriteLine($"Custom File - Successfully count: {failedLeadsCount}");
                                }

                                var newFileRecord = _convertrService.AddConvertrFileRecord(newFileRecordDto);

                                if (newFileRecord == null)
                                {
                                    Console.WriteLine($"Custom File - New file record. Failed to add - CID[{message.CampaignId}] FormId[{message.FormId}] Email[{emailValue.ToString()}]");
                                    continue;
                                }
                                else
                                {
                                    Console.WriteLine($"Custom File - New file record. Successfully added - FileRecord[{newFileRecord.Id}] CID[{newFileRecord.CampaignId}] FormId[{newFileRecord.FormId}] Email[{newFileRecord.Email}]");
                                }
                            }
                            else
                            {
                                Console.WriteLine($"No leads to upload for record - CID[{message.CampaignId}] FormId[{message.FormId}] Email[{emailValue.ToString()}]");
                                continue;
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Convertr Upload Lead Error CID[{message.CampaignId}] FormId[{message.FormId}] Email[{emailValue.ToString()}]- {ex.Message.ToString()}");
                            continue;
                        }
                    }
                }

                newFile.UploadedStatus = (int)UploadedStatusEnum.Uploaded;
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

                if (newFile.SuccessfulLeadsCount > 0)
                {
                    var successGeneratedFile = new GenerateUploadedConvertrFileModel()
                    {
                        UploadedFileId = newFile.Id,
                        RecordStatus = (int)RecordStatusEnum.Success
                    };

                    _efoService.PublishSQSMessage(_leadFileSettings.UploadedConvertFileQueue, JsonConvert.SerializeObject(successGeneratedFile), $"Generated successful lead CID[{message.CampaignId}] FormId[{message.FormId}]");
                }

                if (newFile.FailedLeadsCount > 0)
                {
                    var failedGeneratedFile = new GenerateUploadedConvertrFileModel()
                    {
                        UploadedFileId = newFile.Id,
                        RecordStatus = (int)RecordStatusEnum.Failed
                    };

                    _efoService.PublishSQSMessage(_leadFileSettings.UploadedConvertFileQueue, JsonConvert.SerializeObject(failedGeneratedFile), $"Generated failed lead CID[{message.CampaignId}] FormId[{message.FormId}]");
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
