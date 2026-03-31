namespace Ilanga.InformationSystem.Domain.Contracts.Services
{
    public interface IUserService
    {
        Task<IResponse> AuthenticateAsync(string username, string password, string audience);
        Task<IResponse> ImportAsync(string path, string id);
        Task<IResponse> GetUserById(string id);
        Task<IResponse> GetUserByUserName(string username);
        Task<IResponse> GetUsers();
        Task<IResponse> GetUsers(int page, int size);
        Task<IResponse> Delete(string id);
    }
}
