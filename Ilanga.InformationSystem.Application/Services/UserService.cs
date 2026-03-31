using Ilanga.InformationSystem.Application.ServiceModels;
using Ilanga.InformationSystem.Application.ServiceModels.Response;
using Ilanga.InformationSystem.Domain.Constants;
using Ilanga.InformationSystem.Domain.Contracts;
using Ilanga.InformationSystem.Domain.Contracts.Repository;
using Ilanga.InformationSystem.Domain.Contracts.Services;
using Ilanga.InformationSystem.Domain.Enums;
using Ilanga.InformationSystem.Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualBasic.FileIO;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Ilanga.InformationSystem.Application.Services
{
    public class UserService(
        IConfiguration configuration,
        IJwtService jwtService,
        UserManager<User> userManager,
        IUserRepository userRepository,
        IManufacterRepository manufacterRepository)
        : BaseService(configuration), IUserService
    {
        private IQueryable<UserSM> Users =>
            userRepository
            .Users
            .Where(x => !x.IsDeleted)
            .Select(u => new UserSM
            {
                EmailAddress = u.Email,
                FirstName = u.Name
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .FirstOrDefault(),
                Surname = u.Name
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .LastOrDefault(),
                LastUpdated = u.UpdatedAt,
                DateCreated = u.CreatedAt,
                Id = u.Id,
                IsDeleted = u.IsDeleted,
                LastUpdatedBy = u.LUserUpdate,
                TenantId = u.LTenant
            });
        private readonly IJwtService _jwtService = jwtService;

        public async Task<IResponse> AuthenticateAsync(string username, string password, string audience)
        {
            var claims = new List<Claim>();
            var user = await userManager.FindByEmailAsync(username);
            if (user is null && !(await userManager.CheckPasswordAsync(user, password)))
                return new Response<string> { Succeeded = false, Message = "Invalid username or password" };

            claims.Add(new Claim(JwtRegisteredClaimNames.GivenName, user.Name));
            claims.Add(new Claim(JwtRegisteredClaimNames.Email, user.Email));
            claims.Add(new(ClaimTypes.Name, user.Email));
            claims.Add(new(ClaimTypes.NameIdentifier, user.Id));
            claims.Add(new Claim(ExtendedClaimTypes.TenantId, user.LTenant));

            var roles = await userManager.GetRolesAsync(user);

            if (roles.Any())
                claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));
            var code = _jwtService.GenerateCode(claims, audience, user.LTenant, user.UserName);
            return new Response<string>
            {
                Succeeded = !string.IsNullOrWhiteSpace(code),
                Message = "You have successfullly been authenticated.",
                Value = code
            };

        }

        public async Task<IResponse> GetUserById(string id)
        {
            var user = await Users.FirstOrDefaultAsync(x => x.Id == id);
            if (user is null)
                return new Response<IEnumerable<string>> { Value = ["Selected user does not exists"], Succeeded = false };
            return new Response<UserSM> { Value = user };
        }

        public async Task<IResponse> GetUserByUserName(string username)
        {
            var user = await Users.FirstOrDefaultAsync(x => x.EmailAddress == username);
            if (user is null)
                return new Response<IEnumerable<string>>
                {
                    Value = ["Selected user account does not exists in our application"],
                    Succeeded = false
                };

            return new Response<UserSM> { Value = user, Succeeded = true };
        }

        public async Task<IResponse> ImportAsync(string path, string id)
        {
            await using var fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, true);
            using var reader = new StreamReader(fileStream);
            using var parser = new TextFieldParser(reader)
            {
                TextFieldType = FieldType.Delimited,
                Delimiters = [","],
                HasFieldsEnclosedInQuotes = true
            };

            if (!parser.EndOfData)
                parser.ReadLine();



            var data = new List<UserSM>();
            while (!parser.EndOfData)
            {
                var fields = parser.ReadFields()?.Select(f => f?.Trim()).ToArray();
                if (fields == null || fields.Length < 9)
                    continue;
                var manufactureName = fields[2];
                var manufacture = await manufacterRepository.Manufactures.FirstOrDefaultAsync(x => x.Name == manufactureName);
                data.Add(new UserSM
                {
                    FirstName = fields[0],
                    Surname = fields[1],
                    Manufacturer = manufactureName,
                    EmailAddress = fields[3],
                    IsTenantAdmin = string.Equals(fields[4], "Yes", StringComparison.OrdinalIgnoreCase),
                    IsSuperUser = string.Equals(fields[5], "Yes", StringComparison.OrdinalIgnoreCase),
                    DateCreated = double.TryParse(fields[6], out var dc) ? DateTime.FromOADate(dc) : DateTime.MinValue,
                    LastUpdated = double.TryParse(fields[7], out var dm) ? DateTime.FromOADate(dm) : DateTime.MinValue,
                    IsDeleted = string.Equals(fields[8], "Yes", StringComparison.OrdinalIgnoreCase),
                    TenantId = !string.IsNullOrWhiteSpace(manufacture?.Id) ? manufacture.Id : id
                });
            }

            var users = data
                .Where(x => !string.IsNullOrWhiteSpace(x.TenantId))
                .Select(src => new User
                {
                    IsDeleted = src.IsDeleted,
                    CreatedAt = src.DateCreated,
                    UpdatedAt = src.LastUpdated,
                    LUserUpdate = src.LastUpdatedBy,
                    Email = src.EmailAddress ?? string.Empty,
                    Name = $"{src.Surname ?? string.Empty}, {src.FirstName ?? string.Empty}",
                    UserName = src.EmailAddress ?? string.Empty,
                    LTenant = src.TenantId
                });

            int counter = 0;
            foreach (var email in users.Select(x => x.Email))
            {
                var user = await userManager.FindByEmailAsync(email);
                if (user is not null)
                    continue;

                user = users.First(x => x.Email == email);
                var response = await userManager.CreateAsync(user);
                if (!response.Succeeded)
                    return new Response<IEnumerable<string>>
                    {
                        Message = $"Failed to import user {user.Email}. Please verify user data based on the error messages and try again",
                        Value = response.Errors.Select(x => x.Description)

                    };

                var u = data.First(x => x.EmailAddress == email);
                if (u.IsSuperUser)
                    await userManager.AddToRoleAsync(user, nameof(ERole.Super));

                if (u.IsTenantAdmin)
                    await userManager.AddToRoleAsync(user, nameof(ERole.Operator));

                counter++;
            }
            return new Response<IEnumerable<UserSM>>
            {
                Message = $"Successfully imported {counter} of {users.Count()}",
                Succeeded = counter > 0,
                Value = users.Select(u => new UserSM
                {
                    EmailAddress = u.Email,
                    FirstName = u.Name
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .FirstOrDefault(),
                    Surname = u.Name
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .LastOrDefault(),
                    LastUpdated = u.UpdatedAt,
                    DateCreated = u.CreatedAt,
                    Id = u.Id,
                    IsDeleted = u.IsDeleted,
                    LastUpdatedBy = u.LUserUpdate
                })
            };
        }
         
        public async Task<IResponse> GetUsers()
        {
            var users = await Users.ToListAsync();
            return new Response<IEnumerable<UserSM>> { Value = users, Succeeded = users.Count > 0 };
        }

        public async Task<IResponse> GetUsers(int page, int size)
        {
            var users = await Users
                .Distinct()
                .OrderBy(x => x.Id)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync();
            return new Response<IEnumerable<UserSM>> { Value = users, Succeeded = users.Count > 0 };

        }

        public async Task<IResponse> Delete(string id)
        {
            var user = await userManager.FindByIdAsync(id);
            if (user is null)
                return new Response<IEnumerable<string>>
                {
                    Value = ["Selected user does not exists"],
                    Succeeded = false
                };
            var response = await userManager.DeleteAsync(user);

            if (!response.Succeeded)
                return new Response<IEnumerable<string>>
                {
                    Value = response.Errors.Select(x => x.Description),
                    Succeeded = false
                };
            return new Response<string>
            {
                Succeeded = true,
                Message = $"Successfully deleted user with {user.UserName} account"
            };
        }
    }
}
