using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Base;
using EFO.LD.Core.Models.Formidable;
using EFO.LD.Core.Models.LeadReprocessing;
using EFO.LD.Repositories.EntityFramework.Entities;
using EFO.LD.Service;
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
    public class LeadReprocessingController : ControllerBase
    {
        private readonly ILeadReprocessingService _leadProcessingService;
        public LeadReprocessingController(ILeadReprocessingService leadProcessingService)
        {
            _leadProcessingService = leadProcessingService;
        }

        [HttpPost("getRecords")]
        public IActionResult GetRecords([FromBody] LeadReprocessingRequestModel request)
        {
            try
            {

                var response = _leadProcessingService.GetRecords(request);

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("addRecord")]
        public IActionResult AddLeadProcessingRecord([FromBody] LeadReprocessingModel request)
        {
            try
            {

                var response = _leadProcessingService.AddRecord(request);

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("addRecords")]
        public IActionResult AddLeadProcessingRecords([FromBody] IEnumerable<LeadReprocessingModel> request)
        {
            try
            {

                var response = _leadProcessingService.AddRecords(request);

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("getUnprocessedLeads")]
        public IActionResult GetUnprocessedLeads([FromBody] PaginationModel request)
        {
            try
            {

                var response = _leadProcessingService.GetUnprocessedLeads(request);

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("fileUpload")]
        public IActionResult FileUpload([FromForm] FileUploadRequestModel request)
        {
            try
            {

                var response = _leadProcessingService.FileUpload(request);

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
