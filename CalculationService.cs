using System.Threading.Tasks;

namespace OptimizedProject
{
    public class CalculationService
    {
        private readonly CacheService _cache;

        public CalculationService(CacheService cache)
        {
            _cache = cache;
        }

        public async Task<long> CalculateAsync(int number)
        {
            if (_cache.TryGet(number, out long cached))
            {
                return cached;
            }

            long result = await Task.Run(() =>
            {
                long res = 1;
                for (int i = 1; i <= number; i++)
                {
                    res *= i;
                }
                return res;
            });

            _cache.Set(number, result);

            return result;
        }
    }
}
