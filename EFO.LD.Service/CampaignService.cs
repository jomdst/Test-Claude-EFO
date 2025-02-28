using AutoMapper;
using AutoMapper.Internal;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Contact;
using EFO.LD.Core.Settings;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Service
{
    public class CampaignService : ICampaignService
    {
        EfoSettings _efoSettings;

        IMapper _mapper;
        ICampaignRepository _campaignRepository;

        public CampaignService(IMapper mapper, 
            EfoSettings efoSettings,
            ICampaignRepository campaignRepository)
        {
            _mapper = mapper;
            _efoSettings = efoSettings;
            _campaignRepository = campaignRepository;
        }

        public CampaignContactResponseModel GetCampaignByEmail(string email)
        {
            var response = new CampaignContactResponseModel();

            var campaign = _campaignRepository.GetCampaignByEmail(email);

            if (campaign != null)
            {
                response.Contact = _mapper.Map<CID70523Model>(campaign);
            }

            return response;
        }

        public BoolResponseModel TableExists(string tableName)
        {
            var response = new BoolResponseModel();

            var errorList = new List<string>();

            var tableExist = _campaignRepository.TableExists(tableName);

            if (tableExist != null)
            {
                response.Data.Success = tableExist;
            }
            else
            {
                errorList.Add("Table don't exist");
            }

            if (errorList.Count > 0)
            {
                response.Errors = errorList.ToList();
                response.Data.Success = false;
            }

            return response;
        }

        public CIDContactResponseModel GetContactByCIDAndEmail(string cid, string email)
        {
            var response = new CIDContactResponseModel();

            var errorList = new List<string>();

            var contact = _campaignRepository.GetContactByCIDAndEmail(cid, email);

            if (contact != null && contact.Any())
            {
                response.Contact = JsonConvert.SerializeObject(contact);
            }
            else
            {
                response.Contact = null;
            }

            return response;
        }

    }
}
