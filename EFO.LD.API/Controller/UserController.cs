using AngleSharp.Io;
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
    //[Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserManager _userManager;

        public UserController(IUserManager userManager)
        {
            _userManager = userManager;
        }

        [HttpPost("getUserById")]
        public IActionResult GetUserById([FromBody] UserRequestModel request)
        {
            try
            {
                var response = _userManager.GetUserById(request.UserId);

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("getUserByEmail")]
        public IActionResult GetUserByEmail([FromBody] UserRequestModel request)
        {
            try
            {
                string token = string.Empty;
                string header = string.Empty;

                if (Request.Headers.TryGetValue("Authorization", out var headers))
                {

                    if (!string.IsNullOrWhiteSpace(headers.ToString()))
                    {
                        var bearerToken = headers.ToString().Split(" ");
                        if (bearerToken.Length == 2)
                        {
                            header = bearerToken[1].ToString();
                        }
                    }

                    token = string.IsNullOrEmpty(header) ? string.Empty : header;
                }

                var response = _userManager.GetUserByEmail(request.Email, token);

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("createUser")]
        public IActionResult CreateUser([FromBody] CreateUserRequestModel request)
        {
            try
            {
                var response = _userManager.CreateUser(request);

                return Ok(response);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("getLoggedOnUserUsingToken")]
        public IActionResult GetLoggedOnUserUsingToken([FromBody] LoggedOnUserRequestModel request)
        {
            try
            {
                string token = string.Empty;
                string header = string.Empty;

                if (Request.Headers.TryGetValue("Authorization", out var headers))
                {

                    if (!string.IsNullOrWhiteSpace(headers.ToString()))
                    {
                        var bearerToken = headers.ToString().Split(" ");
                        if (bearerToken.Length == 2)
                        {
                            header = bearerToken[1].ToString();
                        }
                    }

                    token = string.IsNullOrEmpty(header) ? request.UserToken : header;
                }

                var response = _userManager.GetLoggedOnUserUsingToken(token);

                return Ok(response);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("getUserList")]
        public IActionResult GetUserList([FromBody] GetUserListRequestModel request)
        {
            try
            {
                var response = _userManager.GetUserList(request);

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("changePassword")]
        [AllowAnonymous]
        public IActionResult ChangePassword([FromBody] ChangePasswordRequestModel request)
        {
            try
            {
                var response = _userManager.ChangePassword(request);

                return Ok(response);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("setPassword")]
        [AllowAnonymous]
        public IActionResult SetPassword([FromBody] SetPasswordRequestModel request)
        {
            try
            {
                var response = _userManager.SetPassword(request);

                return Ok(response);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("resetPassword")]
        [AllowAnonymous]
        public IActionResult ResetPassword([FromBody] ResetPasswordRequestModel request)
        {
            try
            {
                var response = _userManager.ResetPassword(request);

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return UnprocessableEntity();
            }
        }

        [HttpGet("getJumpCloudUserNameFromEmail/{email}")]
        [AllowAnonymous]
        public IActionResult GetJumpCloudUserNameFromEmail(string email)
        {
            try
            {
                var response = _userManager.GetJumpCloudUserNameFromEmail(email);

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return UnprocessableEntity();
            }
        }

        [HttpPost("jumpcloudLoggedInToken")]
        [AllowAnonymous]
        public IActionResult JumpcloudLoggedInToken([FromBody] JumpcloudLoggedInToken request)
        {
            try
            {
                var response = _userManager.JumpcloudLoggedInToken(request);

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return UnprocessableEntity();
            }
        }
    }
}
