using AutoMapper;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.Service
{
    public class ReprocessLeadsService : IReprocessLeadsService
    {

        EfoSettings _efoSettings;

        IMapper _mapper;
        private readonly IReprocessLeadsRepository _reprocessLeadsrepository;
        public ReprocessLeadsService
            (
            EfoSettings efoSettings,
            IMapper mapper,
            IReprocessLeadsRepository reprocessLeadsRepository) 
        {
            _efoSettings = efoSettings;
            _mapper = mapper;
            _reprocessLeadsrepository = reprocessLeadsRepository;
        }

        public ReprocessLeadsModel AddReprocessLeads(ReprocessLeadsModel model)
        {
            ReprocessLeadsModel response = null;

            var dtoMap = _mapper.Map<ReprocessLeadsDto>(model);

            if (dtoMap != null)
            {
                response = _mapper.Map<ReprocessLeadsModel>(_reprocessLeadsrepository.AddReprocessLeads(dtoMap));
            }

            return response;
        }
    }
}
