using AutoMapper;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Dto.Base;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Base;
using EFO.LD.Core.Models.Convertr;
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

        public InvalidLeadsService(IConvertrGateway convertrGateway,
            IInvalidLeadsRepository invalidLeadsRepository)
        {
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
                DateTime dt = DateTime.UtcNow.Date;
                DateTimeOffset dto = new DateTimeOffset(dt);

                batchLog.CreatedTsStart = dto.ToString("yyyy-MM-ddTHH:mm:sszzz");
            }

            // get first log
            var firstResult = _convertrGateway.GetProcessorJobLeadsByDate(batchLog.CreatedTsStart, 1, 1);
            int leadCount = firstResult.TotalCount;

            if (leadCount < 1)
            {
                batchLog.LeadCount = 0;
                batchLog.CompletedAt = DateTime.UtcNow.Date;
                batchLog.Status = "No Data";
                return UpdateBatchJobLog(batchLog);
            }

            batchLog.CreatedTsStart = firstResult.Items.First().CreatedTs;

            // get last log
            if (leadCount > 1)
            {
                var lastResult = _convertrGateway.GetProcessorJobLeadsByDate(batchLog.CreatedTsStart, int.Parse(firstResult.LastPaginationToken), 1);
                batchLog.CreatedTsEnd = lastResult.Items.Last().CreatedTs;
            }
            else
            {
                batchLog.CreatedTsEnd = firstResult.Items.First().CreatedTs;
            }

            batchLog = UpdateBatchJobLog(batchLog);

            int itemsPerPage = 500;
            int page = 1;
            bool getNextPage = true;

            do
            {
                var result = _convertrGateway.GetProcessorJobLeadsByDate(batchLog.CreatedTsStart, batchLog.CreatedTsEnd, page, itemsPerPage);

                if (result.Items.Count() > 0)
                {
                    foreach (var item in result.Items)
                    {
                        _invalidLeadsRepository.CreateOrUpdateInvalidProcessorJobLead(_mapper.Map<InvalidProcessorJobLeadDto>(item));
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
            int itemsPerPage = 500;
            int page = 1;
            bool getNextPage = true;

            //get leads
            do
            {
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

            //get reasons
            foreach (var lead in leads)
            {
                page = 0;
                getNextPage = true;
                var pagination = new PaginationDto { Skip = 0, IncludeTotal = true, Take = 500 };

                List<InvalidProcessorJobLeadDto> processorJobLeads = new List<InvalidProcessorJobLeadDto>();

                do
                {
                    var processorJobLeadsResult = _invalidLeadsRepository.GetInvalidProcessorJobLeads(campaignId, lead.LeadId, pagination);

                    if (processorJobLeadsResult != null && processorJobLeadsResult.Items.Count() > 0)
                    {
                        processorJobLeads.AddRange(processorJobLeadsResult.Items);
                    }
                    else
                    {
                        getNextPage = false;
                    }

                    pagination.Skip = (page) * pagination.Take;
                    page += 1;

                } while (getNextPage);

                lead.QAFlags = string.Join(" | ", processorJobLeads.Select(x => $"[{x.ProcessorJobId}] {x.Message}"));
                lead.InvalidReasons = string.Join(" | ", processorJobLeads.Select(x => x.CampaignJobLabel));
            }

            return new PaginatedResultModel<LeadModel>()
            {
                Items = leads,
                TotalCount = leads.Count,
                LastPaginationToken = string.Empty
            };
        }
    }
}
