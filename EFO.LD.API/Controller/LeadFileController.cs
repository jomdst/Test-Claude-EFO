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
    public class LeadFileController : ControllerBase
    {
        private ILeadFile _leadFileService;

        //public LeadFileController(ILeadFile leadFileService, IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        //{
        //    _leadFileService = leadFileService;
        //}

        public LeadFileController(ILeadFile leadFileService)
        {
            _leadFileService = leadFileService;
        }

        [HttpGet("monitor")]
        public IActionResult Monitor()
        {
            return new ContentResult() { ContentType = "application/json", Content = "Monitor " + System.DateTime.Now.ToLongTimeString(), StatusCode = 200 };
        }

        [HttpGet("getLeadFileStatus")]
        public IActionResult GetLeadFileStatus()
        {
            try
            {

                var response =  _leadFileService.GetLeadFiles(new LeadFileRequestModel
                {
                    UserId = "this.Email"
                }).GetAwaiter().GetResult();
                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);

            }
        }

        [HttpPost("generateLeadFile")]
        public IActionResult GenerateLeadFile([FromBody] LeadFileRequestModel request)
        {
            try
            {
                request.UserId = "this.Email";
                var response = _leadFileService.GenerateLeadFile(request).GetAwaiter().GetResult();

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);

            }
        }

        [HttpPost("downloadFile")]
        public IActionResult DownloadFile([FromBody] LeadFileRequestModel request)
        {
            try
            {
                request.UserId = "this.Email";
                var response =  _leadFileService.DownloadFile("testId").GetAwaiter().GetResult();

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
