using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models.Contact;
using Microsoft.AspNetCore.Identity;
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
    public class ContactController : ControllerBase
    {
        private readonly IContactService _contactService;
        public ContactController(IContactService contactService)
        {
            _contactService = contactService;
        }

        [HttpPost("getContactByCidAndEmail")]
        public IActionResult GetContactByCidAndEmail([FromBody] ContactRequestModel request)
        {
            try
            {
                var response = _contactService.GetContactByCidAndEmail(request);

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
