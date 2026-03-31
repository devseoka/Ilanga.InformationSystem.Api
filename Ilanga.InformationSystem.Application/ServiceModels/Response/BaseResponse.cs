using Ilanga.InformationSystem.Domain.Contracts;

namespace Ilanga.InformationSystem.Application.ServiceModels.Response
{
    public class BaseResponse : IResponse
    {
        public string Message { get; set; }
        public bool Succeeded { get; set; }
    }
}
