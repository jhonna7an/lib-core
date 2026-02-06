using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace Codi.Core.Caching
{
    public class CacheInMemoryService : ICacheService
    {
        private const int CacheMinutes = 60;
        private readonly IMemoryCache _memoryCache;
        private readonly CacheServiceOptions _options;

        public CacheInMemoryService(IMemoryCache memoryCache, IOptions<CacheServiceOptions> options)
        {
            _memoryCache = memoryCache;
            _options = options.Value;
        }

        public T GetAndSaveByKey<T>(string key, Func<T> function) where T : class
        {
            T entity = GetFromCache<T>(key);
            if (entity != null) return entity;

            entity = function();

            _memoryCache.Set(key, entity, CreateDefaultEntryOptions());

            return entity;
        }

        public async Task<T> GetAndSaveByKeyAsync<T>(string key, Func<Task<T>> function) where T : class
        {
            T entity = GetFromCache<T>(key);
            if (entity != null) return entity;

            entity = await function();

            _memoryCache.Set(key, entity, CreateDefaultEntryOptions());

            return entity;
        }

        public void SaveByKey<T>(string key, T value, TimeSpan offSet)
        {
            var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(offSet)
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(_options.AbsoluteExpirationMinutes));

            if (_options.SizeLimit.HasValue)
                cacheEntryOptions.SetSize(1);

            _memoryCache.Set(key, value, cacheEntryOptions);
        }

        public bool ExistKey(string key)
            => _memoryCache.TryGetValue(key, out _);

        public T Get<T>(string key) where T : class
        {
            _memoryCache.TryGetValue(key, out T cachedResponse);
            return cachedResponse as T;
        }

        private T GetFromCache<T>(string key) where T : class
        {
            var existValue = _memoryCache.TryGetValue(key, out T cachedResponse);
            return existValue ? cachedResponse as T : null!;
        }

        private MemoryCacheEntryOptions CreateDefaultEntryOptions()
        {
            var options = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromMinutes(CacheMinutes))
                .SetAbsoluteExpiration(TimeSpan.FromMinutes(_options.AbsoluteExpirationMinutes));

            if (_options.SizeLimit.HasValue)
                options.SetSize(1);

            return options;
        }
    }
}
