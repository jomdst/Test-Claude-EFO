using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.LeadAutoUpload;
using EFO.LD.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.API.Controller
{
    [Route("[controller]")]
    [ApiController]
    public class LeadAutoUploadController : ContentHubControllerBase
    {
        private ILeadAutoUploadService _leadAutoUploadService;

        public LeadAutoUploadController(IHttpContextAccessor httpContextAccessor, ILeadAutoUploadService leadAutoUploadService) : base(httpContextAccessor)
        {

            _leadAutoUploadService = leadAutoUploadService;
        }

        [HttpGet("getAutoUploads")]
        public async Task<IActionResult> GetAutoUploads([FromQuery] int campaignId)
        {
            try
            {
                var response = await _leadAutoUploadService.GetAutoUploads(new LeadAutoUploadRequestModel
                {
                     LeadAutoUploadInfo = new Core.Dto.LeadAutoUploadDto
                     {
                         CampaignId = campaignId
                     }
                });
                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("updateAutoUploads")]
        public async Task<IActionResult> UpdateAutoUploads([FromBody] LeadAutoUploadRequestModel request)
        {
            try
            {
                var response = await _leadAutoUploadService.UpdateAutoLeadUpload(request);

                return Ok();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("initRecord")]
        public async Task<IActionResult> InitRecord([FromBody] LeadAutoUploadPublishingModel request)
        {
            try
            {
                await _leadAutoUploadService.PublishCreateAutoLeadUpload(request);

                return Ok();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("publishLead")]
        public async Task<IActionResult> publishLead([FromBody] LeadAutoUploadPublishingModel request)
        {
            try
            {
                await _leadAutoUploadService.SendQueueAutoLeadUpload(request);

                return Ok();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }
    }
}
