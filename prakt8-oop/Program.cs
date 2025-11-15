using System;
using System.Diagnostics;
using System.Threading.Tasks;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Введіть N: ");
        int n = int.Parse(Console.ReadLine());

        Console.WriteLine("\n--- Синхронне виконання ---");
        var sw1 = Stopwatch.StartNew();
        try
        {
            long resultSync = SumOfSquares(n);
            sw1.Stop();
            Console.WriteLine($"Результат: {resultSync}");
            Console.WriteLine($"Час виконання (sync): {sw1.ElapsedMilliseconds} мс");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Помилка: " + ex.Message);
        }

        Console.WriteLine("\n--- Асинхронне виконання ---");
        var sw2 = Stopwatch.StartNew();
        try
        {
            long resultAsync = SumOfSquaresAsync(n).Result;   // або await у async Main
            sw2.Stop();
            Console.WriteLine($"Результат: {resultAsync}");
            Console.WriteLine($"Час виконання (async): {sw2.ElapsedMilliseconds} мс");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Помилка: " + ex.Message);
        }

        Console.WriteLine("\n--- Аналіз ефективності ---");
        if (sw2.ElapsedMilliseconds < sw1.ElapsedMilliseconds)
            Console.WriteLine("Асинхронне виконання швидше.");
        else if (sw2.ElapsedMilliseconds > sw1.ElapsedMilliseconds)
            Console.WriteLine("Синхронне виконання швидше.");
        else
            Console.WriteLine("Час виконання однаковий.");

        Console.ReadLine();
    }

    // -----------------------------
    // СИНХРОННИЙ МЕТОД
    // -----------------------------
    static long SumOfSquares(int n)
    {
        if (n < 0)
            throw new ArgumentException("N не може бути від’ємним.");

        long sum = 0;

        for (int i = 1; i <= n; i++)
        {
            sum += (long)i * i;

            // Емуляція важких обчислень
            Task.Delay(1).Wait();
        }

        return sum;
    }

    // -----------------------------
    // АСИНХРОННИЙ МЕТОД
    // -----------------------------
    static async Task<long> SumOfSquaresAsync(int n)
    {
        if (n < 0)
            throw new ArgumentException("N не може бути від’ємним.");

        long sum = 0;

        for (int i = 1; i <= n; i++)
        {
            sum += (long)i * i;

            // Асинхронне очікування (не блокує потік)
            await Task.Delay(1);
        }

        return sum;
    }
}
