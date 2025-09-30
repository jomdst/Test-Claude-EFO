using AutoMapper;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.AutoUploadMockData;
using EFO.LD.Core.Models.Contact;
using EFO.LD.Core.Models.ConvertrLeadUpload;
using EFO.LD.Core.Models.ConvertrPublisher;
using EFO.LD.Core.Models.LeadDownloadedDetails;
using EFO.LD.Core.Models.SQS;
using EFO.LD.Core.Models.UploadedConvertr;
using EFO.LD.Service;
using Microsoft.AspNetCore.Mvc;

namespace EFO.LD.API.Controller
{
    [Route("[controller]")]
    [ApiController]
    public class EfoController : ControllerBase
    {
        IMapper _mapper;
        private readonly IEfoService _efoService;
        private readonly IConvertrService _convertrService;

        public EfoController(
            IMapper mapper, 
            IEfoService efoService,
            IConvertrService convertrService)
        {
            _mapper = mapper;
            _efoService = efoService;
            _convertrService = convertrService;
        }

        [HttpPost("getEfoSubmission")]
        public IActionResult GetEfoSubmission([FromBody] GetEfoSubmissionRequestModel request)
        {
            try
            {

                var response = _efoService.GetEfoSubmission(request).GetAwaiter().GetResult();

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("upsertSubmission")]
        public IActionResult UpsertSubmission([FromBody] EFOSubmissionModel request)
        {
            try
            {
                var dtoMap = _mapper.Map<EFOSubmissionDto>(request);

                var response = _efoService.UpsertSubmission(dtoMap).GetAwaiter().GetResult();

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("getEfoSubmissions")]
        public IActionResult GetEfoSubmissions([FromBody] EfoSubmissionListRequestModel request)
        {
            try
            {
                var response = _efoService.GetSubmissions(request).GetAwaiter().GetResult();

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpDelete("deleteAll")]
        public IActionResult DeleteAll()
        {
            try
            {
                _efoService.DeleteAll().GetAwaiter().GetResult();

                return Ok();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("getEntries")]
        public IActionResult GetEntries([FromBody] EntryRequestModel request)
        {
            try
            {
                var response = _efoService.GetEntries(request.Site, request.TimeInSeconds, request.CampaignId);

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("getLeadFileTemplate")]
        public IActionResult GetLeadFileTemplate([FromBody] GetLeadFileTemplateRequestModel request)
        {
            try
            {
                var response = _efoService.ProcessLeadFileTemplate(request.CampaignId, request.FormId);

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("upsertLeadFileTemplate")]
        public IActionResult UpsertLeadFileTemplate([FromBody] LeadFileTemplateModel request)
        {
            try
            {
                var dtoMap = _mapper.Map<LeadFileTemplateDto>(request);

                var response = _efoService.UpsertLeadFileTemplate(dtoMap).GetAwaiter().GetResult();

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("processLead")]
        public IActionResult ProcessLead([FromBody] EFOSubmissionEntryModel request)
        {
            try
            {
                _efoService.PublishSubmissionEntry(request).GetAwaiter().GetResult();

                return Ok();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);

            }
        }

        [HttpPost("updateEventBridgeRule")]
        public IActionResult UpdateEventBridgeRule([FromBody] EventBridgeScheduleRequestModel request)
        {
            try
            {
                var response = _efoService.UpdateEventBridgeRule(request);

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);

            }
        }

        [HttpPost("exportLeads")]
        public async Task<IActionResult> ExportLeads([FromBody] LeadFileRequestModel request)
        {
            try
            {
                var response = await _efoService.ExportLeads(request.CampaignId, request.FormId, request.DateStart, request.DateEnd);

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);

            }
        }

        [HttpPost("getEfoRecords")]
        public IActionResult GetEfoRecords([FromBody] EfoRecordsListRequestModel request)
        {
            try
            {

                var response = _efoService.GetEfoRecords(request).GetAwaiter().GetResult();

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("updateEfoConvertrUpload")]
        public IActionResult UpdateEfoConvertrUpload([FromBody] UpdateEfoConvertrUpload request)
        {
            try
            {

                var response = _efoService.UpdateEfoConvertrUpload(request).GetAwaiter().GetResult();

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("getRecordsByCampaignAndForm")]
        public IActionResult GetRecordsByCampaignAndForm([FromBody] EfoRecordsByCampaignAndFormIdRequestModel request)
        {
            try
            {

                var response = _efoService.GetRecordsByCampaignAndForm(request).GetAwaiter().GetResult();

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("updateCampaignForms")]
        public IActionResult updateCampaignForms([FromBody] UpdateRecordsByCampaignAndFormIdRequestModel request)
        {
            try
            {

                var response = _efoService.updateCampaignForms(request).GetAwaiter().GetResult();

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("updateVisibilityTimeout")]
        public IActionResult UpdateVisibilityTimeout([FromBody] SQSVisibilityTimeoutRequestModel request)
        {
            try
            {

                var response = _efoService.UpdateVisibilityTimeout(request);

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("purgeQueue")]
        public IActionResult PurgeQueue([FromBody] SQSPurgeQueueRequestModel request)
        {
            try
            {

                var response = _efoService.PurgeQueue(request);

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("createNewWPSetting")]
        public IActionResult CreateNewWPSetting([FromBody] WPSettingModel request)
        {
            try
            {
                Console.WriteLine($"Create New WP Settings API");

                var response = _efoService.CreateNewWPSetting(request);

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpGet("getLatestWPSettings")]
        public IActionResult GetLatestWpSettings()
        {
            try
            {
                Console.WriteLine($"Get Latest WP Settings API");

                var response = _efoService.GetLatestWpSettings();

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("WPSubmission")]
        public IActionResult WPSubmission([FromBody] EntryResultModel request)
        {
            try
            {
                _efoService.PublishEfoEntry(request).GetAwaiter().GetResult();

                return Ok();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);

            }
        }

        [HttpPost("readQueueMessages")]
        public IActionResult ReadQueueMessages([FromBody] SQSReadQueueMessageRequestModel request)
        {
            try
            {
                var response = _efoService.ReadQueueMessages(request);

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);

            }
        }

        [HttpPost("downloadConvertrFile")]
        public async Task<IActionResult> DownloadConvertrFile([FromBody] GenerateUploadedConvertrFileModel request)
        {
            try
            {

                var response = await _convertrService.DownloadConvertrFile(request);

                var result = new
                {
                    PresignedUrl = response
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);

            }
        }

        [HttpPost("uploadConvertFile")]
        public async Task<IActionResult> UploadConvertFile([FromForm] UploadFileRequestModel request)
        {
            try
            {
                var response = await _convertrService.UploadConvertFile(request);

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);

            }
        }

        [HttpPost("getUploadedFileConvertrFiles")]
        public IActionResult GetUploadedFileConvertrFiles([FromBody] UploadedConvertrFileListRequestModel request)
        {
            try
            {
                var response = _convertrService.GetUploadedConvertrFiles(request);

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);

            }
        }

        [HttpPost("addLeadDownloadedDetail")]
        public IActionResult AddLeadDownloadedDetail([FromBody] LeadDownloadedRequestModel request)
        {
            try
            {
                request.IPAddress = Request.Headers["X-Forwarded-For"].FirstOrDefault() ?? HttpContext.Connection.RemoteIpAddress?.ToString();

                Console.WriteLine($"IPA: {request.IPAddress}");

                var response = _efoService.AddLeadDownloadedDetail(request);

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);

            }
        }

        [HttpPost("publishUploadedConvertrFile")]
        public IActionResult PublishUploadedConvertrFile([FromBody] GenerateUploadedConvertrFileModel request)
        {
            try
            {

                var response = _efoService.PublishUploadedConvertrFile(request);

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);

            }
        }

        [HttpPost("publishConvertrLeadUpload")]
        public IActionResult PublishConvertrLeadUpload([FromBody] ConvertrLeadUploadModel request)
        {
            try
            {

                var response = _efoService.PublishConvertrLeadUpload(request);

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);

            }
        }

        [HttpPost("publishConvertrPublisher")]
        public IActionResult PublishConvertrPublisher([FromBody] PublisherModel request)
        {
            try
            {

                var response = _efoService.PublishConvertrPublisher(request);

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);

            }
        }

        [HttpPost("autoUploadMockData")]
        public IActionResult AutoUploadMockData([FromForm] AutoUploadMockDataRequestModel request)
        {
            try
            {

                var response = _efoService.AutoUploadMockData(request);

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);

            }
        }
    }
}
