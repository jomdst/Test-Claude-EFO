using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.Adestra;
using EFO.LD.Core.Models.Formidable;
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

        [HttpGet("searchCampaignByCampaignId/{campaignId}")]
        public IActionResult SearchCampaignByCampaignId(int campaignId)
        {
            try
            {

                var response = _adestraService.SearchCampaignByCampaignId(campaignId);

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpGet("getFormFields/{formId}")]
        public IActionResult GetFormFields(int formId)
        {
            try
            {

                var response = _adestraService.GetFormFields(formId);

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("postToWordpress")]
        public IActionResult PostToWordpress([FromBody] PostFieldModel request)
        {
            try
            {

                var response = _adestraService.PostToWordpress(request);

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
