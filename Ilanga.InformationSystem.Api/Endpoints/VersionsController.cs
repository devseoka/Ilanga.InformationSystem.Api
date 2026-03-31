using Ilanga.InformationSystem.Application.ServiceModels.Response;
using Ilanga.InformationSystem.Domain.Contracts.Services;
using Microsoft.AspNetCore.Mvc;

namespace Ilanga.InformationSystem.Api.Endpoints
{
    public class VersionsController(IVersionService versionService, IFileService fileService) : ApiBaseController
    {
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery]string id)
        {
            var response = await versionService.FindByIdAsync(id);
            if(!response.Succeeded)
                return BadRequest(response);
            return Ok(response);
        }
        [HttpDelete]
        public async Task<IActionResult> Delete([FromQuery] string id) {
            var response = await versionService.Delete(id);
            if (!response.Succeeded)
                return BadRequest(response);
            return Ok(response);
        }
        [HttpPost]
        public async Task<IActionResult> Import(IFormFile file)
        {
            if (file is null || file.Length < 1)
                return BadRequest(new Response<string[]> { Value = ["File is required", "Import csv or xlxs file"] });

            var response = await fileService.UploadAsync(file.OpenReadStream(), "Versions", file.FileName, file.ContentType, TenantId);
            if (!response.Succeeded)
                return BadRequest(response);
            var path = ((Response<string>)response).Value;

            response = await versionService.ImportAsync(path, TenantId);
            if (!response.Succeeded)
                return BadRequest(response);

            return Ok(response);
        }
    }
}
