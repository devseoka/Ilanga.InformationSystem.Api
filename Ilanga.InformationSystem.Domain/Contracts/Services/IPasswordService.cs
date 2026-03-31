using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ilanga.InformationSystem.Domain.Contracts.Services
{
    public interface IPasswordService
    {
        Task<IResponse> ForgotPasswordAsync(string email);
        Task<IResponse> ResetPasswordAsync(string id, string code, string password);
    }
}
