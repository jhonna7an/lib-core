namespace Codi.Core.Caching
{
    public interface ICacheService
    {
        T GetAndSaveByKey<T>(string key, Func<T> function) where T : class;
        Task<T> GetAndSaveByKeyAsync<T>(string key, Func<Task<T>> function) where T : class;
        T Get<T>(string key) where T : class;
        void SaveByKey<T>(string key, T value, TimeSpan offSet);
        bool ExistKey(string key);
    }
}
