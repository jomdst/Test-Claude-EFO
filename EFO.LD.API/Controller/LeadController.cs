using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models.Convertr;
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
    public class LeadController : ContentHubControllerBase
    {
        IInvalidLeadsService _invalidLeadsService;

        public LeadController(IInvalidLeadsService invalidLeadsService, IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            _invalidLeadsService = invalidLeadsService;
        }

        [HttpGet("monitor")]
        public IActionResult Monitor()
        {
            return new ContentResult() { ContentType = "application/json", Content = "Monitor " + System.DateTime.Now.ToLongTimeString(), StatusCode = 200 };
        }

        [HttpGet("getinvalidleads")]
        public IActionResult GetInvalidLeads(int campaignId)
        {
            try
            {
                Console.WriteLine("getinvalidleads");

                var result = _invalidLeadsService.GetLeads(campaignId);

                var response = new LeadsListResponseModel();
                response.Data.Items = result.Items.ToList();
                response.Data.Count = response.Data.Items.Count;
                response.Data.TotalCount = result.TotalCount;

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());

                return UnprocessableEntity(ex.Message);
            }
        }
    }
}
