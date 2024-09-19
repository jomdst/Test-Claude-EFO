
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using Microsoft.AspNetCore.Authorization;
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
    public class AuthController : ControllerBase
    {
        private readonly IUserManager _userManager;

        public AuthController(IUserManager userManager)
        {
            _userManager = userManager;
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public IActionResult Login([FromBody] LoginModel request)
        {
            try
            {
                var response = _userManager.UserLogin(request);

                return Ok(response);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("/oauth/token")]
        [AllowAnonymous]
        public IActionResult Token(string body)
        {
            try
            {
                using (var content = new StreamContent(Request.Body))
                {
                    body = content.ReadAsStringAsync().GetAwaiter().GetResult();
                }

                var response = _userManager.AuthenticateIntegration(body);

                return Ok(response);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("createIntegratedUser")]
        [AllowAnonymous]
        public IActionResult CreateIntegratedUser([FromBody] CreateIntegratedUserRequestModel request)
        {
            try
            {
                var response = _userManager.CreateIntegratedUser(request);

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
