namespace Codi.Core.Http
{
    public interface IHttpResponse<T> where T : class
    {
        int StatusCode { get; }
        string? Result { get; }
        T? DeserializedResult { get; }
    }
}
