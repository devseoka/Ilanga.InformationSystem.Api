using Ilanga.InformationSystem.Application.ServiceModels.Response;
using Ilanga.InformationSystem.Domain.Contracts.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Ilanga.InformationSystem.Api.Endpoints
{
    public class UsersController(IFileService fileService, IUserService userService) : ApiBaseController
    {
        private readonly IUserService _userService = userService;
        private readonly IFileService _fileService = fileService;

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery]int pageNumber, [FromQuery] int pageSize)
        {
            var response = await _userService.GetUsers(pageNumber, pageSize);
            return Ok(response);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> Get([FromRoute] string id)
        {
            var response = await _userService.GetUserById(id);
            if(!response.Succeeded)
                return BadRequest(response);

            return Ok(response);
        }
        [HttpPost]
        public async Task<IActionResult> Import(IFormFile file)
        {
            if (file is null || file.Length < 1)
                return BadRequest(new Response<string[]> { Value = ["File is required", "Upload csv or xlsx document"], Succeeded = false });


            var response = await _fileService.UploadAsync(file.OpenReadStream(), "Users", file.FileName, file.ContentType,
                User.FindFirstValue(ClaimTypes.NameIdentifier));
            if (!response.Succeeded)
                return BadRequest(response);
            var path = ((Response<string>)response).Value;
            response = await _userService.ImportAsync(path, TenantId);
            if (!response.Succeeded)
                return BadRequest(response);
            return Ok(response);

        }
        [HttpDelete]
        public async Task<IActionResult> Delete([FromQuery]string id)
        {
            var response = await _userService.Delete(id);
            if (!response.Succeeded)
                return BadRequest(response);
            return Ok(response);
        }
    }
}
