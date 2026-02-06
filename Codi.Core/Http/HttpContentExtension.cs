using Codi.Core.Diagnostics;
using Codi.Core.Exceptions;
using System.Text.Json;

namespace Codi.Core.Http
{
    public static class HttpContentExtension
    {
        public static async Task<T> DeserializeContentAsync<T>(this HttpContent httpContent) where T : class
        {
            try
            {
                string content = await httpContent.ReadAsStringAsync();
                return JsonSerializer.Deserialize<T>(content)!;
            }
            catch (Exception ex)
            {
                throw JsonSerializationException.Instance("Ocurrio un error al intentar deserializar la respuesta")
                    .AddExceptionStackDetail(ex.Message, ExceptionStatusEnum.Unsolved);
            }
        }

        public static T DeserializeContent<T>(this HttpContent httpContent) where T : class
        {
            try
            {
                using var stream = httpContent.ReadAsStream();
                return JsonSerializer.Deserialize<T>(stream)!;
            }
            catch (Exception ex)
            {
                throw JsonSerializationException.Instance("Ocurrio un error al intentar deserializar la respuesta")
                    .AddExceptionStackDetail(ex.Message, ExceptionStatusEnum.Unsolved);
            }
        }
    }
}
