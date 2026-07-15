using Microsoft.Extensions.Caching.Memory;
using Product.Application.Common.Interfaces;

namespace Product.Infrastructure.Cache
{
    public class StatusCache : IStatusCache
    {
        private readonly IMemoryCache _memoryCache;
        private readonly Dictionary<int, string> _statuses;

        public StatusCache(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
            _statuses = new Dictionary<int, string>
            {
                { 0, "Inactive" },
                { 1, "Active" }
            };
        }

        public string GetStatusName(int statusCode)
        {
            var cacheKey = $"Status_{statusCode}";

            if (_memoryCache.TryGetValue(cacheKey, out string? cachedName) && cachedName != null)
                return cachedName;

            if (!_statuses.TryGetValue(statusCode, out var name))
                return "Unknown";

            _memoryCache.Set(cacheKey, name, TimeSpan.FromMinutes(5));

            return name;
        }
    }
}
