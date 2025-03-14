using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using EFO.LD.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EFO.LD.API.Controller
{
    [Route("[controller]")]
    [ApiController]
    public class TALSuppressionController : ContentHubControllerBase
    {
        private readonly ITALSuppressionService _talSuppressionService;

        public TALSuppressionController(IHttpContextAccessor httpContextAccessor, TALSuppressionService talSuppressionService) : base(httpContextAccessor)
        {
            _talSuppressionService = talSuppressionService;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload([FromBody] TALFileUploadRequestModel request)
        {
            try
            {
                Console.WriteLine("Getting TAL Suppression download url.");

                if (request == null)
                {
                    Console.WriteLine("Request is null");
                    throw new Exception("Request in null");
                }

                var result = await _talSuppressionService.UploadFile(request);

                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);

            }
        }

        [HttpPost("getdownloadurl")]
        public async Task<IActionResult> GetDownloadUrl([FromBody] TALSuppressionRequestModel request)
        {
            try
            {
                Console.WriteLine("Getting TAL Suppression download url.");

                if (request == null)
                {
                    Console.WriteLine("Request is null");
                    throw new Exception("Request in null");
                }

                var result = await _talSuppressionService.GetDownloadUrl(request);

                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("gettaldownloadurl")]
        public async Task<IActionResult> GeTALDownloadUrl(string id)
        {
            try
            {
                return await GetDownloadUrl(new TALSuppressionRequestModel { Id = id, FileType = Core.Enums.TALSuppressionFileTypeEnum.TALFile });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("getsuppressiondownloadurl")]
        public async Task<IActionResult> GeSuppressionDownloadUrl(string id)
        {
            try
            {
                return await GetDownloadUrl(new TALSuppressionRequestModel { Id = id, FileType = Core.Enums.TALSuppressionFileTypeEnum.SuppressionFile });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("getrawtaldownloadurl")]
        public async Task<IActionResult> GeRawTALDownloadUrl(string id)
        {
            try
            {
                return await GetDownloadUrl(new TALSuppressionRequestModel { Id = id, FileType = Core.Enums.TALSuppressionFileTypeEnum.RawTALFile });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message.ToString());
                return BadRequest(ex);
            }
        }

        [HttpPost("publishSuppression")]
        public async Task<IActionResult> PublishSuppression(string id)
        {
            try
            {
                Console.WriteLine($"Apply TAL suppression for id:[{id}].");

                var response = await _talSuppressionService.PublishSuppression(id);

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
