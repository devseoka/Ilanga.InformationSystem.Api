using Ilanga.InformationSystem.Application.ServiceModels.Response;
using Ilanga.InformationSystem.Domain.Contracts;
using Ilanga.InformationSystem.Domain.Contracts.Services;
using Ilanga.InformationSystem.Domain.Models;
using Microsoft.AspNetCore.Identity;
using System.Net;

namespace Ilanga.InformationSystem.Application.Services
{
    public class PasswordService(UserManager<User> userManager) : IPasswordService
    {
        public async Task<IResponse> ResetPasswordAsync(string id, string code, string password)
        {
            var user = await userManager.FindByIdAsync(id);
            if (user is null)
                return new Response<string[]> { Succeeded = false, Value = ["Selected user does not exists"] };
            if (string.IsNullOrEmpty(code))
                return new Response<string[]> { Succeeded = false, Value = ["Invalid validation code"] };
            if (string.IsNullOrWhiteSpace(password))
                return new Response<string[]> { Succeeded = false, Value = ["Password must have at least 8 characters"] };
            var response =await userManager.ResetPasswordAsync(user, code, password);
            if (!response.Succeeded)
            {
                var errors = response.Errors.Select(x => x.Description);
                return new Response<string[]> { Message = "Failed to reset password", Succeeded = response.Succeeded, Value = [..errors] };
            }
            return new Response<string> { Message = "You have successfully resetted your account's password", Succeeded = response.Succeeded };
        }

        public async Task<IResponse> ForgotPasswordAsync(string email)
        {
            var user = await userManager.FindByEmailAsync(email);
            if(user is null)
                return new Response<string[]> { Succeeded = false, Value = ["Selected user does not exists"] };
            var code = await userManager.GeneratePasswordResetTokenAsync(user);
            if (string.IsNullOrEmpty(code))
                return new Response<string[]> { Succeeded = false, Value = ["Failed to reset your account's password."] };
            return new Response<string> { Message = "A Password reset link has been sent to your account's email address", Value = WebUtility.UrlEncode(code), Succeeded = true };
        }
    }
}
