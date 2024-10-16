using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EFO.LD.Core.ContentHub;
using EFO.LD.Core.Utils;
using Microsoft.AspNetCore.Mvc;

namespace EFO.LD.API.Controller
{
    [Route("[controller]")]
    [ApiController]
    public class SecretController : ControllerBase
    {
        [HttpPost("updateSecret")]
        public async Task<IActionResult> UpdateSecret([FromBody] UpdateSecretRequestModel request)
        {
            try
            {
                Console.WriteLine("UpdateSecret");

                await SecretManagerHelper.UpdateSecret(request.Name, request.Value);

                return Ok();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());

                return UnprocessableEntity(ex.Message);
            }
        }

        [HttpPost("getSecret")]
        public async Task<IActionResult> GetSecret([FromBody] GetSecretRequestModel request)
        {
            try
            {
                Console.WriteLine("GetSecret");

                var result = await SecretManagerHelper.GetAwsSecret<dynamic>(request.Name);

                return Ok(result.ToString());
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());

                return UnprocessableEntity(ex.Message);
            }
        }
    }
}
