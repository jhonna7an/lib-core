using System.Text;
using System.Text.Json;

namespace Codi.Core.Http
{
    public class HttpResponseModel<T> : IHttpResponse<T> where T : class
    {
        private static readonly JsonSerializerOptions DefaultSerializerOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private readonly byte[]? _content;
        private readonly JsonSerializerOptions _serializerOptions;
        private string? _result;
        private T? _deserializedResult;
        private bool _resultMaterialized;
        private bool _deserializedMaterialized;

        public int StatusCode { get; }

        public string? Result
        {
            get
            {
                if (!_resultMaterialized)
                {
                    if (_content is { Length: > 0 })
                        _result = Encoding.UTF8.GetString(_content);

                    _resultMaterialized = true;
                }

                return _result;
            }
        }

        public T? DeserializedResult
        {
            get
            {
                if (!_deserializedMaterialized)
                {
                    if (_content is { Length: > 0 })
                        _deserializedResult = JsonSerializer.Deserialize<T>(_content, _serializerOptions);

                    _deserializedMaterialized = true;
                }

                return _deserializedResult;
            }
        }

        private HttpResponseModel(int statusCode, byte[]? content, JsonSerializerOptions serializerOptions)
        {
            StatusCode = statusCode;
            _content = content;
            _serializerOptions = serializerOptions;
        }

        public static async Task<HttpResponseModel<T>> InstanceAsync(
            HttpResponseMessage httpResponseMessage,
            JsonSerializerOptions? jsonSerializerOptions = null
        )
        {
            byte[]? content = null;

            if (httpResponseMessage.IsSuccessStatusCode && httpResponseMessage.Content is not null)
                content = await httpResponseMessage.Content.ReadAsByteArrayAsync();

            return new HttpResponseModel<T>(
                (int)httpResponseMessage.StatusCode,
                content,
                jsonSerializerOptions ?? DefaultSerializerOptions);
        }
    }
}
