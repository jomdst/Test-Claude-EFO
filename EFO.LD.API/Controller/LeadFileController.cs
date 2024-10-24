using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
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
    public class LeadFileController : ContentHubControllerBase
    {
        private ILeadFile _leadFileService;

        public LeadFileController(ILeadFile leadFileService, IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _leadFileService = leadFileService;
        }

        [HttpGet("getLeadFileStatus")]
        public async Task<IActionResult> GetLeadFileStatus([FromQuery]string username)
        {
            try
            {

                var response = await _leadFileService.GetLeadFiles(new LeadFileRequestModel
                {
                    Username = username
                });
                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);

            }
        }

        [HttpPost("generateLeadFile")]
        public async Task<IActionResult> GenerateLeadFile([FromBody] LeadFileRequestModel request)
        {
            try
            {
                //request.Username = this.Email;
                
                var response = await _leadFileService.GenerateLeadFile(request);

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);

            }
        }

        [HttpPost("downloadFile")]
        public async Task<IActionResult> DownloadFile([FromBody] LeadFileRequestModel request)
        {
            try
            {
                request.Username = this.Email;
                var response = await _leadFileService.DownloadFile("testId");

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
