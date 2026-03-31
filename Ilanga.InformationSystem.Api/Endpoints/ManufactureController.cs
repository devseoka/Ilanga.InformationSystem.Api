using Ilanga.InformationSystem.Application.ServiceModels.Response;
using Ilanga.InformationSystem.Domain.Contracts.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Ilanga.InformationSystem.Api.Endpoints
{
    public class ManufacturesController(IFileService fileService, IManufactureService manufactureService) : ApiBaseController
    {
        [HttpPost]
        public async Task<IActionResult> Import(IFormFile file)
        {
            if (file is null || file.Length < 1)
                return BadRequest(new Response<string[]> { Value = ["File is required", "Upload csv or xlsx document"], Succeeded = false });

            var response = await fileService.UploadAsync(file.OpenReadStream(), "Manufactures", file.FileName, file.ContentType,
                User.FindFirstValue(ClaimTypes.NameIdentifier));
            
            if (!response.Succeeded)
                return BadRequest(response);
            var path = ((Response<string>)response).Value;
            response = await manufactureService.ImportAsync(path, TenantId);
            return Ok(response);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> Get([FromRoute]string id)
        {
            var response = await manufactureService.GetManufactureById(id);
            if (!response.Succeeded)
                return BadRequest(response);
            return Ok(response);
        }
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery]int page, [FromQuery]int size)
        {
            var response = await manufactureService.GetManufactures(page, size);
            if (!response.Succeeded)
                return BadRequest(response);
            return Ok(response);
        }
        [HttpDelete]
        public async Task<IActionResult> Delete([FromQuery]string id)
        {
            var response = await manufactureService.Delete(id);
            if (!response.Succeeded)
                return BadRequest(response);
            return Ok(response);
        }
    }
}
