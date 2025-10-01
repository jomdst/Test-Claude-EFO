using AutoMapper;
using DocumentFormat.OpenXml.Drawing.Charts;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Extensions;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Base;
using EFO.LD.Core.Models.Convertr;
using EFO.LD.Core.Utils;
using EFO.LD.Gateways.Convertr;
using EFO.LD.Repositories.EntityFramework.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EFO.LD.Service
{
    public class InvalidLeadsService : IInvalidLeadsService
    {
        IMapper _mapper;
        private readonly IConvertrGateway _convertrGateway;
        private readonly IInvalidLeadsRepository _invalidLeadsRepository;

        public InvalidLeadsService(IMapper mapper,
            IConvertrGateway convertrGateway,
            IInvalidLeadsRepository invalidLeadsRepository)
        {
            _mapper = mapper;
            _convertrGateway = convertrGateway;
            _invalidLeadsRepository = invalidLeadsRepository;
        }

        public InvalidLeadsBatchJobLogModel CreateBatchJobLog()
        {
            return _invalidLeadsRepository.CreateOrUpdateInvalidLeadsBatchJobLog(new InvalidLeadsBatchJobLogDto
            {
                StartedAt = DateTime.UtcNow,
                Status = "Started"
            }) is InvalidLeadsBatchJobLogDto dto ? _mapper.Map<InvalidLeadsBatchJobLogModel>(dto) : null;
        }

        public InvalidLeadsBatchJobLogModel UpdateBatchJobLog(InvalidLeadsBatchJobLogModel model)
        {
            var result = _invalidLeadsRepository.CreateOrUpdateInvalidLeadsBatchJobLog(_mapper.Map<InvalidLeadsBatchJobLogDto>(model));

            return result is InvalidLeadsBatchJobLogDto dto ? _mapper.Map<InvalidLeadsBatchJobLogModel>(dto) : null;
        }

        public PaginatedResultModel<InvalidLeadsBatchJobLogModel> GetBatchJobLogs(PaginationDto pagination)
        {
            var result = _invalidLeadsRepository.GetInvalidLeadsBatchJobLogs(pagination);
            return result is PaginatedResultDto<InvalidLeadsBatchJobLogDto> paginatedResult ? new PaginatedResultModel<InvalidLeadsBatchJobLogModel>
            {
                Items = _mapper.Map<InvalidLeadsBatchJobLogModel[]>(paginatedResult.Items),
                TotalCount = paginatedResult.TotalCount,
            } : null;
        }

        public InvalidLeadsBatchJobLogModel GetLatestInvalidLeadsBatchJobLog()
        {
            var result = _invalidLeadsRepository.GetLatestInvalidLeadsBatchJobLog();
            return result is InvalidLeadsBatchJobLogDto dto ? _mapper.Map<InvalidLeadsBatchJobLogModel>(dto) : null;
        }

        public InvalidLeadsBatchJobLogModel GetInvalidLeadsBatchJobLog(long id)
        {
            var result = _invalidLeadsRepository.GetInvalidLeadsBatchJobLog(id);
            return result is InvalidLeadsBatchJobLogDto dto ? _mapper.Map<InvalidLeadsBatchJobLogModel>(dto) : null;
        }

        public InvalidLeadsBatchJobLogModel SaveProcessorJobLeads()
        {
            var batchLog = new InvalidLeadsBatchJobLogModel()
            {
                StartedAt = DateTime.UtcNow.Date,
                Status = "Started"
            };

            var latestBatchLog = GetLatestInvalidLeadsBatchJobLog();

            if (latestBatchLog != null)
            {
                //Console.WriteLine($"Another instance of invalid leads list is already running. Exiting this instance.");
                //MetricUtils.RecordCounter(MetricConstants.InvalidLeads.PROCESS_LEADS_LIST_CRAWLER_ALREADY_RUNNING_COUNT);
                //return;

                batchLog.CreatedTsStart = latestBatchLog.CreatedTsEnd;
            }
            else
            {
                //DateTime dt = DateTime.Now.Date;
                batchLog.CreatedTsStart = DateTime.Now.Date.ConvertToEasternTime();
            }

            // get first log
            var firstResult = _convertrGateway.GetProcessorJobLeads(1, 1);
            int leadCount = 0;

            if (firstResult.Items.Count() < 1)
            {
                batchLog.CreatedTsEnd = batchLog.CreatedTsStart;
                batchLog.LeadCount = 0;
                batchLog.CompletedAt = DateTime.UtcNow.Date;
                batchLog.Status = "No Data";
                return UpdateBatchJobLog(batchLog);
            }

            batchLog.CreatedTsEnd = firstResult.Items.First().CreatedTs;
            
            batchLog = UpdateBatchJobLog(batchLog);

            int itemsPerPage = 100;
            int page = 1;
            bool getNextPage = true;
            DateTime createdTsStart = batchLog.CreatedTsStart;

            do
            {
                var result = _convertrGateway.GetProcessorJobLeads(page, itemsPerPage);

                if (result.Items.Count() > 0)
                {
                    var dtos =new List<InvalidProcessorJobLeadDto>();

                    foreach (var item in result.Items)
                    {
                        if (createdTsStart.CompareTo(item.CreatedTs) > 0)
                        {
                           getNextPage = false;
                            break;
                        }

                        var dto = _mapper.Map<InvalidProcessorJobLeadDto>(item);
                        dto.InvalidLeadsBatchJobLogId = batchLog.Id;
                        dtos.Add(dto);

                        leadCount++;
                    }

                    if (dtos.Count > 0)
                    {
                        _invalidLeadsRepository.CreateInvalidProcessorJobLead(dtos);
                    }

                    page += 1;
                }
                else
                {
                    getNextPage = false;
                }
            } while (getNextPage);

            batchLog.LeadCount = leadCount;
            batchLog.CompletedAt = DateTime.UtcNow.Date;
            batchLog.Status = "Completed";

            return UpdateBatchJobLog(batchLog);
        }

        public PaginatedResultModel<LeadModel> GetLeads(int campaignId)
        {
            var leads = new List<LeadModel>();
            int itemsPerPage = 100;
            int page = 1;
            bool getNextPage = true;

            LogUtils.LogInfo($"Start Get Invalid lead reasons for campaignId:[{campaignId}]");

            //get leads
            
            do
            {
                LogUtils.LogInfo($"Get Invalid leads for campaignId:[{campaignId}] page:[{page}]");
                PaginatedResultModel<LeadModel> result = _convertrGateway.GetInvalidLeads(campaignId, page, itemsPerPage);

                if (result.Items.Count() > 0)
                {
                    leads.AddRange(result.Items.ToList());
                    page += 1;
                }
                else
                {
                    getNextPage = false;
                }
            } while (getNextPage);
            LogUtils.LogInfo($"Total Invalid leads for campaignId:[{campaignId}] count:[{leads.Count}]");

            // get invalid reasons from db first
            LogUtils.LogInfo($"Get Invalid lead reasons from db for campaignId:[{campaignId}]");
            var invalidReasonsFromDb = GetInvalidReasonsFromDb(campaignId);
            LogUtils.LogInfo($"Total Invalid lead reasons from db for campaignId:[{campaignId}] count:[{invalidReasonsFromDb.Count}]");
            if (invalidReasonsFromDb != null && invalidReasonsFromDb.Count > 0)
            {
                foreach (var lead in leads)
                {
                    var invalidsForLead = invalidReasonsFromDb.Where(x => x.LeadId == lead.LeadId).ToList();
                    if (invalidsForLead.Count > 0)
                    {
                        lead.QAFlags = string.Join(" | ", invalidsForLead.Select(x => $"[{x.ProcessorJobId}] {x.Message}"));
                        lead.InvalidReasons = string.Join(" | ", invalidsForLead.Select(x => x.CampaignJobLabel));
                        LogUtils.LogInfo($"Found Invalid lead reasons from db for leadId:[{lead.LeadId}]");
                    }
                }
            }
            LogUtils.LogInfo($"Get Invalid lead reasons from db completed for campaignId:[{campaignId}]");

            // for each lead, if not found, get from convertr
            var leadsToProcess = leads.Where(x => string.IsNullOrEmpty(x.InvalidReasons) || string.IsNullOrEmpty(x.QAFlags));
            int leadsToProcessCount = leadsToProcess.Count();
            if (leadsToProcessCount > 0)
            {
                LogUtils.LogInfo($"Get Invalid lead reasons from convertr for campaignId:[{campaignId}]");
                LogUtils.LogInfo($"Total Invalid leads to process from convertr for campaignId:[{campaignId}] count:[{leadsToProcessCount}]");

                page = 0;
                do
                {
                    LogUtils.LogInfo($"Get Invalid lead reasons from convertr for campaignId:[{campaignId}] page:[{page}]");
                    leadsToProcess = leads.Where(x => string.IsNullOrEmpty(x.InvalidReasons) || string.IsNullOrEmpty(x.QAFlags)).Skip(page++).Take(50);
                    if (leadsToProcess.Count() > 0)
                    {
                        GetInvalidReasonsFromConvertr(leadsToProcess);
                    }
                } while (leadsToProcess.Count() > 0);

                LogUtils.LogInfo($"Get Invalid lead reasons from convertr completed for campaignId:[{campaignId}]");
            }

            LogUtils.LogInfo($"End Get Invalid lead reasons for campaignId:[{campaignId}]");

            return new PaginatedResultModel<LeadModel>()
            {
                Items = leads,
                TotalCount = leads.Count,
                LastPaginationToken = string.Empty
            };
        }

        private LeadModel GetInvalidReasonsFromDb(LeadModel lead)
        {
            int page = 0;
            bool getNextPage = true;
            var pagination = new PaginationDto { Skip = 0, IncludeTotal = true, Take = 500 };

            List<InvalidProcessorJobLeadDto> processorJobLeads = new List<InvalidProcessorJobLeadDto>();

            do
            {
                var processorJobLeadsResult = _invalidLeadsRepository.GetInvalidProcessorJobLeads(lead.CampaignId, lead.LeadId, pagination);

                if (processorJobLeadsResult != null && processorJobLeadsResult.Items.Count() > 0)
                {
                    processorJobLeads.AddRange(processorJobLeadsResult.Items);
                }
                else
                {
                    getNextPage = false;
                }

                page += 1;
                pagination.Skip = (page) * pagination.Take;
            } while (getNextPage);
            

            lead.QAFlags = string.Join(" | ", processorJobLeads.Select(x => $"[{x.ProcessorJobId}] {x.Message}"));
            lead.InvalidReasons = string.Join(" | ", processorJobLeads.Select(x => x.CampaignJobLabel));

            return lead;
        }

        private List<InvalidProcessorJobLeadDto> GetInvalidReasonsFromDb(int campaignId)
        {
            int page = 0;
            bool getNextPage = true;
            var pagination = new PaginationDto { Skip = 0, IncludeTotal = true, Take = 500 };

            List<InvalidProcessorJobLeadDto> processorJobLeads = new List<InvalidProcessorJobLeadDto>();

            do
            {
                var processorJobLeadsResult = _invalidLeadsRepository.GetInvalidProcessorJobLeads(campaignId, pagination);

                if (processorJobLeadsResult != null && processorJobLeadsResult.Items.Count() > 0)
                {
                    processorJobLeads.AddRange(processorJobLeadsResult.Items);
                }
                else
                {
                    getNextPage = false;
                }

                page += 1;
                pagination.Skip = (page) * pagination.Take;

            } while (getNextPage);

            return processorJobLeads;
        }

        private LeadModel GetInvalidReasonsFromConvertr(LeadModel lead)
        {
            int processorJobsPage = 1;
            bool hasNextPage = true;
            int resultCount = 0;
            List<ProcessorJobLeadModel> processorJobLeads = new List<ProcessorJobLeadModel>();

            do
            {
                var processorJobLeadsResult = _convertrGateway.GetProcessorJobLeadsByLeadId(lead.LeadId, processorJobsPage, 100);

                if (processorJobLeadsResult != null && processorJobLeadsResult.Items.Count() > 0)
                {
                    processorJobLeads.AddRange(processorJobLeadsResult.Items);

                    resultCount += processorJobLeadsResult.Items.Count();

                    if (processorJobLeadsResult.TotalCount < 1 || resultCount >= processorJobLeadsResult.TotalCount)
                    {
                        hasNextPage = false;
                    }
                }
                else
                {
                    hasNextPage = false;
                }

                processorJobsPage += 1;

            } while (hasNextPage);

            if (processorJobLeads.Count > 0)
            {
                //save to database
                _invalidLeadsRepository.CreateInvalidProcessorJobLead(_mapper.Map<List<InvalidProcessorJobLeadDto>>(processorJobLeads));

                lead.QAFlags = string.Join(" | ", processorJobLeads.Select(x => $"[{x.ProcessorJobId}] {x.Message}"));
                lead.InvalidReasons = string.Join(" | ", processorJobLeads.Select(x => x.CampaignJobLabel));
            }

            return lead;
        }

        private IEnumerable<LeadModel> GetInvalidReasonsFromConvertr(IEnumerable<LeadModel> leads)
        {
            int processorJobsPage = 1;
            bool hasNextPage = true;
            int resultCount = 0;
            List<ProcessorJobLeadModel> processorJobLeads = new List<ProcessorJobLeadModel>();
            List<long> leadIds = leads.Select(x => x.LeadId).ToList();

            do
            {
                var processorJobLeadsResult = _convertrGateway.GetProcessorJobLeadsByLeadId(leadIds, processorJobsPage, 100);

                if (processorJobLeadsResult != null && processorJobLeadsResult.Items.Count() > 0)
                {
                    processorJobLeads.AddRange(processorJobLeadsResult.Items);

                    //save to database
                    _invalidLeadsRepository.CreateInvalidProcessorJobLead(_mapper.Map<List<InvalidProcessorJobLeadDto>>(processorJobLeadsResult.Items));

                    resultCount += processorJobLeadsResult.Items.Count();

                    if (processorJobLeadsResult.TotalCount < 1 || resultCount >= processorJobLeadsResult.TotalCount)
                    {
                        hasNextPage = false;
                    }
                }
                else
                {
                    hasNextPage = false;
                }

                processorJobsPage += 1;

            } while (hasNextPage);

            if (processorJobLeads.Count > 0)
            {
                foreach (var lead in leads)
                {
                    var invalidsForLead = processorJobLeads.Where(x => x.LeadId == lead.LeadId).ToList();
                    if (invalidsForLead.Count > 0)
                    {
                        lead.QAFlags = string.Join(" | ", invalidsForLead.Select(x => $"[{x.ProcessorJobId}] {x.Message}"));
                        lead.InvalidReasons = string.Join(" | ", invalidsForLead.Select(x => x.CampaignJobLabel));
                    }
                }
            }

            return leads;
        }
    }
}
