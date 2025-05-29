using EFO.LD.Core.Models.Contact;
using EFO.LD.Gateways.Contact;
using Microsoft.AspNetCore.Mvc;

namespace EFO.LD.API.Controller
{
    [Route("[controller]")]
    [ApiController]
    public class ContactController : ControllerBase
    {
        private readonly IContactGateway _contactGateway;
        public ContactController(IContactGateway contactGateway)
        {
            _contactGateway = contactGateway;
        }

        [HttpPost("getContactByCidAndEmail")]
        public IActionResult GetContactByCidAndEmail([FromBody] ContactRequestModel request)
        {
            try
            {
                var response = _contactGateway.GetContactByCidAndEmail(request);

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
