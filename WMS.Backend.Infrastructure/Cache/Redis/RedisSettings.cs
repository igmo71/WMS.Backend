namespace WMS.Backend.Infrastructure.Cache.Redis
{
    internal class RedisSettings
    {
        internal const string Section = "Redis";

        public string? Configuration { get; set; }
        public long AbsoluteExpirationRelativeToNow { get; set; } = 60; // min
        public long SlidingExpiration { get; set; } = 10; // mim
    }
}
