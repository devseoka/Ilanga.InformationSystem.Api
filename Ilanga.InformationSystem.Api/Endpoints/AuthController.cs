using Ilanga.InformationSystem.Application.Requests;
using Ilanga.InformationSystem.Domain.Contracts.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ilanga.InformationSystem.Api.Endpoints
{
    public class AuthController(IUserService userService) : ApiBaseController
    {
        private readonly IUserService _userService = userService;
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> SignInWithUserNameAndPassword([FromBody]AuthenticateRequest request)
        {
            var response = await _userService.AuthenticateAsync(request.UserName, request.Password, RequestUrl);
            if (!response.Succeeded)
                return BadRequest(response);

           return Ok(response);
        }
    }
}
