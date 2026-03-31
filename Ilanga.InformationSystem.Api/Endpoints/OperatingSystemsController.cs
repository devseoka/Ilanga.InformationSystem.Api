using Ilanga.InformationSystem.Application.ServiceModels.Response;
using Ilanga.InformationSystem.Domain.Contracts.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Ilanga.InformationSystem.Api.Endpoints
{
    public class OperatingSystemsController(IOperatingSystemService operatingSystemService, IFileService fileService) : ApiBaseController
    {
        [HttpGet("{id}")]
        public async Task<IActionResult> Get([FromRoute] string id)
        {
            var response = await operatingSystemService.FindByIdAsync(id);
            if (!response.Succeeded)
                return BadRequest(response);
            return Ok(response);
        }
        [HttpDelete]
        public async Task<IActionResult> Delete([FromQuery] string id)
        {
            var response = await operatingSystemService.Delete(id);
            if (!response.Succeeded)
                return BadRequest(response);
            return Ok(response);
        }
        [HttpPost]
        public async Task<IActionResult> ImportAync(IFormFile file)
        {
            if (file is null || file.Length < 1)
                return BadRequest(new Response<string[]> { Value = ["File is required", "Import csv or xlxs file"] });
            var response = await fileService.UploadAsync(file.OpenReadStream(), "OperatingSystems", file.FileName,
                                                        file.ContentType, User.FindFirstValue(ClaimTypes.NameIdentifier));
            if (!response.Succeeded)
                return BadRequest(response);

            var path = ((Response<string>)response).Value;
            response = await operatingSystemService.ImportAsync(path, TenantId);
            if(!response.Succeeded)
                return BadRequest(response);

            return Ok(response);
        }
    }
}
