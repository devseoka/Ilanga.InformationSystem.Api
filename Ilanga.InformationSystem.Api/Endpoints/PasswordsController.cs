using Ilanga.InformationSystem.Application.Requests;
using Ilanga.InformationSystem.Domain.Contracts.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace Ilanga.InformationSystem.Api.Endpoints
{
    public class PasswordsController(IPasswordService passwordService) : ApiBaseController
    {
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPasswordAsync([FromQuery] string username)
        {
            var response = await passwordService.ForgotPasswordAsync(username);
            if (!response.Succeeded)
                return BadRequest(response);

            //TODO: Implement an email service to send the code and front-end url to the user
            return Ok(response);
        }
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPasswordAsync([FromRoute]string id, [FromQuery] string code, [FromBody]PasswordRequest request)
        {
            var response = await passwordService.ResetPasswordAsync(id, code, request.Password);
            if (!response.Succeeded)
                return BadRequest(response);
            return Ok(response);
        }
    }
}
