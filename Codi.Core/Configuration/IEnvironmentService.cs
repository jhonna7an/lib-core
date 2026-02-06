namespace Codi.Core.Configuration
{
    public interface IEnvironmentService
    {
        string GetByKey(string key);
        string GetByKeyFull(string key);
        T GetByKeyFull<T>(string key);

        /// <summary>
        /// Obtiene una variable de entorno que contiene JSON y la deserializa al tipo T.
        /// </summary>
        T GetJsonByKey<T>(string key) where T : class;

        /// <summary>
        /// Obtiene una variable de entorno que contiene una URL y la normaliza (sin barra final).
        /// Permite concatenar de forma segura: $"{baseUrl}/path"
        /// </summary>
        string GetUrlByKey(string key);

        /// <summary>
        /// Obtiene una URL base y la concatena con el path de forma segura,
        /// manejando las barras automáticamente.
        /// </summary>
        string GetUrlByKey(string key, string path);
    }
}
