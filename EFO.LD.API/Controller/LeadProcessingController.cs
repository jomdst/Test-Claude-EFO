using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Formidable;
using EFO.LD.Core.Models.LeadProcessing;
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
    public class LeadProcessingController : ControllerBase
    {
        private readonly ILeadProcessingService _leadProcessingService;
        public LeadProcessingController(ILeadProcessingService leadProcessingService)
        {
            _leadProcessingService = leadProcessingService;
        }

        [HttpPost("getRecords")]
        public IActionResult GetRecords([FromBody] LeadProcessingRequestModel request)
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
        public IActionResult AddLeadProcessingRecord([FromBody] LeadProcessingModel request)
        {
            try
            {

                var response = _leadProcessingService.AddLeadProcessingRecord(request);

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("addRecords")]
        public IActionResult AddLeadProcessingRecords([FromBody] IEnumerable<LeadProcessingModel> request)
        {
            try
            {

                var response = _leadProcessingService.AddLeadProcessingRecords(request);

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
