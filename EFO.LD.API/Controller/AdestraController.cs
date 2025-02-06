using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Adestra;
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
    public class AdestraController : ControllerBase
    {
        private readonly IAdestraService _adestraService;
        public AdestraController(
            IAdestraService adestraService) 
        {
            _adestraService = adestraService;
        }

        [HttpGet("getContactByContactId/{contactId}")]
        public IActionResult GetContactByContactId(int contactId)
        {
            try
            {

                var response = _adestraService.GetContactByContactId(contactId);

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("getEvents")]
        public IActionResult GetEvents([FromBody] AdestraEventSearchRequestModel request)
        {
            try
            {

                var response = _adestraService.GetEvents(request);

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpGet("getLatestConfiguration")]
        public IActionResult GetLatestConfiguration()
        {
            try
            {

                var response = _adestraService.GetLatestConfiguration();

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("createConfig")]
        public IActionResult CreateConfig([FromBody] AdestraConfigurationModel request)
        {
            try
            {

                var response = _adestraService.CreateConfig(request);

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
