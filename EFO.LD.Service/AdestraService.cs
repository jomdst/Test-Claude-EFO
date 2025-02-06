using AutoMapper;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models.Adestra;
using EFO.LD.Core.Settings;
using EFO.LD.Gateways.Adestra;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Service
{
    public class AdestraService : IAdestraService
    {
        IMapper _mapper;
        EfoSettings _efoSettings;
        private readonly IAdestraGateway _adestraGateway;
        private readonly IAdestraRepository _adestraRepository;

        public AdestraService(
            IMapper mapper,
            EfoSettings efoSettings, 
            IAdestraGateway adestraGateway,
            IAdestraRepository adestraRepository) 
        {
            _mapper = mapper;
            _efoSettings = efoSettings;
            _adestraGateway = adestraGateway;
            _adestraRepository = adestraRepository;
        }

        public AdestraContactResponseModel GetContactByContactId(int contactId)
        {
            var response = new AdestraContactResponseModel();

            var errorList = new List<string>();

            var contact = _adestraGateway.GetContactByContactId(contactId);

            if (contact != null) 
            {
                response.Data.Items = contact;
            }
            else
            {
                errorList.Add("No result");
            }

            if(errorList.Any())
            {
                response.Data.Success = false;
                response.Errors = errorList;
            }

            return response;
        }

        public AdestraSearchResponseModel GetEvents(AdestraEventSearchRequestModel request)
        {
            var response = new AdestraSearchResponseModel();

            var errorList = new List<string>();

            var events = _adestraGateway.GetEvents(request);

            if(events.Events.Any())
            {
                response.Data.Items = events.Events;
                response.Data.Count = events.Events.Count();
            }
            else
            {
                errorList.Add("No result");
            }

            if (errorList.Any())
            {
                response.Data.Success = false;
                response.Errors = errorList;
            }

            return response;
        }

        public AdestraConfigurationResponseModel GetLatestConfiguration()
        {
            var response = new AdestraConfigurationResponseModel();

            var errorList = new List<string>();

            var adestra = _adestraRepository.GetLatestConfiguration();

            if (adestra != null)
            {
                response.Data.Items = _mapper.Map<AdestraConfigurationModel>(adestra);
            }
            else
            {
                errorList.Add("No result");
            }

            if (errorList.Any())
            {
                response.Data.Success = false;
                response.Errors = errorList;
            }

            return response;
        }

        public AdestraConfigurationResponseModel CreateConfig(AdestraConfigurationModel request)
        {
            var response = new AdestraConfigurationResponseModel();

            var errorList = new List<string>();

            var dtopMap = _mapper.Map<AdestraConfigurationDto>(request);

            if(dtopMap != null)
            {
                dtopMap.IsDeleted = false;

                var adestra = _adestraRepository.CreateConfiguration(dtopMap);

                if (adestra != null)
                {
                    response.Data.Items = _mapper.Map<AdestraConfigurationModel>(adestra);
                }
                else
                {
                    errorList.Add("Error added configuration");
                }
            }
            else
            {
                errorList.Add("Bad request");
            }
            
            if (errorList.Any())
            {
                response.Data.Success = false;
                response.Errors = errorList;
            }

            return response;
        }
    }
}
