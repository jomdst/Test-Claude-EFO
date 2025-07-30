using Amazon;
using Amazon.SQS;
using Amazon.SQS.Model;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Enums;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Core.Models.ContentHub;
using EFO.LD.Core.Models.LeadFile;
using EFO.LD.Core.Settings;
using EFO.LD.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Stripe.Forwarding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFO.LD.API.Controller
{
    [Route("[controller]")]
    [ApiController]
    public class LeadFileController : ContentHubControllerBase
    {
        private ILeadFile _leadFileService;
        private IConvertrService _convertrService;
        private LeadFileSettings _leadFileSettings;
        private AmazonSQSClient _sqsClient;

        public LeadFileController(ILeadFile leadFileService, IConvertrService convertrService, IHttpContextAccessor httpContextAccessor, LeadFileSettings leadFileSettings) : base(httpContextAccessor)
        {
            _leadFileService = leadFileService;
            _leadFileSettings = leadFileSettings;
            _convertrService = convertrService;

            var region = RegionEndpoint.GetBySystemName(_leadFileSettings.AWSRegion);

            _sqsClient = new AmazonSQSClient(region);
        }

        [HttpGet("getLeadFileStatus")]
        public async Task<IActionResult> GetLeadFileStatus([FromQuery] string username)
        {
            try
            {
                var response = await _leadFileService.GetLeadFiles(new LeadFileRequestModel
                {
                    Username = (string.IsNullOrWhiteSpace(username)) ? this.Email : username
                });
                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("getLeadFileList")]
        public async Task<IActionResult> GetLeadFileList([FromBody] LeadFileRequestModel request)
        {
            try
            {
                Console.WriteLine("Getting lead files list.");

                if (request == null)
                {
                    Console.WriteLine("Request is null");
                    throw new Exception("Request in null");
                }

                var result = await _leadFileService.GetLeadFileList(request);

                var response = new LeadFileListResponseModel();
                response.Data.Items = result.Items.ToList();
                response.Data.Count = response.Data.Items.Count;
                response.Data.TotalCount = result.TotalCount;
                response.LastPaginationToken = result.LastPaginationToken;

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("generateLeadFile")]
        public async Task<IActionResult> GenerateLeadFile([FromBody] LeadFileRequestModel request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Username))
                    request.Username = this.Email;              
               
                request = await _leadFileService.CreateFile(request);

                Console.WriteLine($"Sending leadFileRequest to queue {_leadFileSettings.LeadFileQueueUrl}. {JsonConvert.SerializeObject(request)} ");

                var messageRequest = new SendMessageRequest(_leadFileSettings.LeadFileQueueUrl, JsonConvert.SerializeObject(request));
                await _sqsClient.SendMessageAsync(messageRequest);

                Console.WriteLine($"Done Sending leadFileRequest");

                var response = await _leadFileService.GetLeadFiles(request);

                return Ok(response);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);

            }
        }

        [HttpPost("downloadFile")]
        public async Task<IActionResult> DownloadFile([FromBody] LeadFileRequestModel request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Username))
                    request.Username = this.Email;

                var ipAddress = Request.Headers["X-Forwarded-For"].FirstOrDefault() ?? HttpContext.Connection.RemoteIpAddress?.ToString();

                Console.WriteLine($"IPA: {ipAddress}");

                var response = await _leadFileService.DownloadFile(request);

                var result = new
                {
                    PresignedUrl = response
                };
                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);

            }
        }

        [HttpPost("updateLeadFile")]
        public async Task<IActionResult> UpdateLeadFile([FromBody] LeadFileDownloadModel request)
        {
            try
            {

                var response = await _leadFileService.UpdateLeadFile(request);

                if (response != null)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }
                
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);

            }
        }

        [HttpPost("updateExtractedLeadFile")]
        public async Task<IActionResult> updateExtractedLeadFile([FromBody] UpdateExtractedLabelRequestModel request)
        {
            try
            {

                var response = await _leadFileService.UpdateExtractedLeadFile(request);

                if (response != null)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);

            }
        }

        [HttpPost("updateUploadedConvertrFileLabel")]
        public IActionResult UpdateUploadedConvertrFileLabel([FromBody] UpdateUploadedLabelRequestModel request)
        {
            try
            {

                var response = _convertrService.UpdateUploadedConvertrFileLabel(request);

                if (response != null)
                {
                    return Ok(response);
                }
                else
                {
                    return BadRequest(response);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);

            }
        }
    }
}
