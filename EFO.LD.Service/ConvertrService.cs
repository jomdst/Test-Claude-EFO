using Amazon.EventBridge.Model.Internal.MarshallTransformations;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Convertr;
using EFO.LD.Core.Models.ConvertrPublisher;
using EFO.LD.Core.Settings;
using EFO.LD.Core.Utils;
using EFO.LD.Gateways.Convertr;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Service
{
    public class ConvertrService : IConvertrService
    {
        EfoSettings _efoSettings;
        private readonly IConvertrGateway _convertrGateway;
        private readonly IConvertrRepository _convertrRepository;
        private readonly IAdestraRepository _adestraRepository;

        public ConvertrService(
            EfoSettings efoSettings,
            IConvertrGateway convertrGateway,
            IConvertrRepository convertrRepository,
            IAdestraRepository adestraRepository) 
        {
            _efoSettings = efoSettings;
            _convertrGateway = convertrGateway;
            _convertrRepository = convertrRepository;
            _adestraRepository = adestraRepository;
        }

        #region ConvertrPublisher

        public ConvertrPublisherFieldDto AddPublisherField(ConvertrPublisherFieldDto dto)
        {
            return _convertrRepository.AddPublisherField(dto);
        }

        public ConvertrPublisherFieldDto GetPublisherFields(int campaignId, int formId)
        {
            return _convertrRepository.GetPublisherFields(campaignId, formId);
        }

        public ConvertrPublisherFieldDto GetConvertrFields(int campaignId, int formId)
        {
            ConvertrPublisherFieldDto convertrCampaignFields = null;

            // get wp settings and check if convertr is enabled
            var wpSettings = _adestraRepository.GetLatestWPSetting();

            convertrCampaignFields = this.GetPublisherFields(campaignId, formId);

            // Check if form fields exist in the db
            if (convertrCampaignFields == null && wpSettings != null && wpSettings.IsConvertrEnabled.HasValue && wpSettings.IsConvertrEnabled.Value)
            {
                Console.WriteLine($"No form fields save in the db. CID[{campaignId}] FormId[{formId}]");

                // get form fields in convertr api
                var convertrFormFields = _convertrGateway.GetFields(campaignId, formId);

                if (convertrFormFields == null)
                {
                    Console.WriteLine($"No form fields found for CID[{campaignId}] formId[{formId}] in convertr");
                }
                else
                {
                    Console.WriteLine($"Save new form fields in the database. CID[{campaignId}] formId[{formId}]");

                    var publisherFields = new ConvertrPublisherFieldDto()
                    {
                        CampaignId = campaignId,
                        FormId = convertrFormFields.FirstOrDefault().FormId,
                        FormName = convertrFormFields.FirstOrDefault().FormName,
                        FormFields = JsonConvert.SerializeObject(convertrFormFields.FirstOrDefault().Fields)
                    };

                    convertrCampaignFields = this.AddPublisherField(publisherFields);

                    if (convertrCampaignFields == null)
                    {
                        Console.WriteLine($"Failed to save fields found for CID[{campaignId}] formId[{formId}] in convertr");
                    }
                    else
                    {
                        Console.WriteLine($"Successfully save fields to db found for CID[{campaignId}] formId[{formId}] in convertr");
                    }

                }
            }

            return convertrCampaignFields;
        }

        #endregion

        #region UploadedConvertrFiles

        public UploadedConvertrFilesDto AddConvertrFile(UploadedConvertrFilesDto dto)
        {
            return _convertrRepository.AddConvertrFile(dto);
        }

        public UploadedConvertrFilesDto UpdateConvertrFile(UploadedConvertrFilesDto dto)
        {
            return _convertrRepository.UpdateConvertrFile(dto);
        }

        public UploadedConvertrFilesDto GetConvertrFileById(long id)
        {
            return _convertrRepository.GetConvertrFileById(id);
        }

        public UploadedConvertrFilesDto GetConvertrFileByCampaignIdAndFormId(int campaignId, int formId)
        {
            return _convertrRepository.GetConvertrFileByCampaignIdAndFormId(campaignId, formId);
        }

        #endregion

        #region UploadedConvertrFileRecords

        public UploadedConvertrFileRecordsDto AddConvertrFileRecord(UploadedConvertrFileRecordsDto dto)
        {
            return _convertrRepository.AddConvertrFileRecord(dto);
        }

        public UploadedConvertrFileRecordsDto GetConvertrRecordFileById(long id)
        {
            return _convertrRepository.GetConvertrRecordFileById(id);
        }

        public PaginatedResultDto<UploadedConvertrFileRecordsDto> GetConvertrFileByCampaignIdAndFormId(int campaignId, int formId, PaginationDto pagination)
        {
            return _convertrRepository.GetConvertrFileByCampaignIdAndFormId(campaignId, formId, pagination);
        }

        #endregion
    }
}
