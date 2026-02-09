using System.Collections.Concurrent;

namespace OptimizedProject
{
    public class CacheService
    {
        private readonly ConcurrentDictionary<int, long> _cache
            = new ConcurrentDictionary<int, long>();

        public bool TryGet(int key, out long value)
        {
            return _cache.TryGetValue(key, out value);
        }

        public void Set(int key, long value)
        {
            _cache[key] = value;
        }
    }
}
