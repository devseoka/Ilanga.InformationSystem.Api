using Ilanga.InformationSystem.Application.ServiceModels.Response;
using Ilanga.InformationSystem.Domain.Contracts;
using Ilanga.InformationSystem.Domain.Contracts.Services;
using Microsoft.AspNetCore.Mvc;

namespace Ilanga.InformationSystem.Api.Endpoints
{
    public class ProductsController(IProductService productService, IFileService fileService) : ApiBaseController
    {
        [HttpPost]
        public async Task<IActionResult> ImportAsync(IFormFile file)
        {
            if (file is null || file.Length < 1)
                return BadRequest(new Response<string[]> { Value = ["File is required", "Upload csv or xlsx document"], Succeeded = false });

            var response = await fileService.UploadAsync(file.OpenReadStream(), "Catalogs", file.FileName, file.ContentType, TenantId);
            if (!response.Succeeded)
                return BadRequest(response);

            var path = ((Response<string>)response).Value;
            response = await productService.ImportAsync(path, TenantId);
            if (!response.Succeeded)
                return BadRequest(response);

            return Ok(response);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAsync([FromRoute]string id)
        {
            var response = await productService.FindProductByIdAsync(id);
            if (!response.Succeeded)
                return BadRequest(response);

            return Ok(response);
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteAsync([FromQuery]string id) 
        {
            var response = await productService.DeleteAsync(id);
            if (!response.Succeeded)
                return BadRequest(response);

            return Ok(response);
        }
    }
}
