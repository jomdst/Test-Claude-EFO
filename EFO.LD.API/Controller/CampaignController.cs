using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models.Contact;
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
    public class CampaignController : ControllerBase
    {
        private readonly ICampaignService _campaignService;
        public CampaignController(ICampaignService campaignService) 
        {
            _campaignService = campaignService;
        }

        [HttpGet("getCampaignByEmail/{email}")]
        public IActionResult GetCampaignByEmail(string email)
        {
            try
            {
                var response = _campaignService.GetCampaignByEmail(email);

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);

            }
        }

        [HttpGet("getTableName/{tableName}")]
        public IActionResult GetTableName(string tableName)
        {
            try
            {
                var response = _campaignService.TableExists(tableName);

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);

            }
        }

        [HttpGet("getContactByCIDAndEmail/{cid}/{email}")]
        public IActionResult GetContactByCIDAndEmail(string cid, string email)
        {
            try
            {
                var response = _campaignService.GetContactByCIDAndEmail(cid, email);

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
