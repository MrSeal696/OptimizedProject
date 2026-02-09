using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace OptimizedProject
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Введите числа через пробел:");

            string input = Console.ReadLine();
            string[] parts = input.Split(' ');

            List<int> numbers = parts.Select(int.Parse).ToList();

            var cacheService = new CacheService();
            var calculationService = new CalculationService(cacheService);

            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            var tasks = numbers.Select(n =>
                calculationService.CalculateAsync(n)).ToList();

            var results = await Task.WhenAll(tasks);

            for (int i = 0; i < numbers.Count; i++)
            {
                Console.WriteLine($"Факториал {numbers[i]} = {results[i]}");
            }

            stopwatch.Stop();
            Console.WriteLine($"Время выполнения: {stopwatch.ElapsedMilliseconds} мс");
        }
    }
}
