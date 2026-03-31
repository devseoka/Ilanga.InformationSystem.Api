namespace Ilanga.InformationSystem.Application.ServiceModels.Response
{
    public sealed class Response<T> : BaseResponse where T: class
    {
        public T Value { get; set; }
    }
}
