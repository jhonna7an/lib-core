namespace Codi.Core.Caching
{
    public class CacheServiceOptions
    {
        public long? SizeLimit { get; set; } = 1024;
        public int AbsoluteExpirationMinutes { get; set; } = 480;
    }
}
