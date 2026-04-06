using System.Diagnostics;
using System.Text;
using Fibonacci;

class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("1 - часові заміри послідовного алгоритму");
        Console.WriteLine("2 - часові заміри паралельного алгоритму");
        Console.WriteLine("3 - перевірка роботи послідовного алгоритму");
        Console.WriteLine("4 - перевірка роботи паралельного алгоритму");
        Console.WriteLine("Інше число - прогрів");
        Console.WriteLine("Введіть вибір: ");
        var choice = Console.ReadLine();
        switch (choice)
        {
            case "1":
                DurationTimeOfSequenceAlgorithm();
                break;
            case "2":
                DurationTimeOfParallelAlgorithm();
                break;
            case "3":
                CheckSequenceAlgorithm();
                break;
            case "4":
                CheckParallelAlgorithm();
                break;
            default:
                WarmUp();
                break;
        }
    }

    private static void WarmUp()
    {
        int[] testValues = [5_000_000, 10_000_000];

        foreach (var n in testValues)
        {
            FibonacciMatrixMult.Fibonacci(n);
            FibonacciMatrixMultParalleled.Fibonacci(n, 2);
            FibonacciMatrixMultParalleled.Fibonacci(n);
        }
    }

    private static void CheckSequenceAlgorithm()
    {
        Console.WriteLine("Послідовний алгоритм:");
        for (var i = 1; i <= 10; i++)
        {
            Console.WriteLine($"F({i}) = {FibonacciMatrixMult.Fibonacci(i)}");
        }
    }

    private static void CheckParallelAlgorithm()
    {
        int[] arrayOfN = [5_000_000, 10_000_000, 20_000_000, 40_000_000, 80_000_000];

        foreach (var n in arrayOfN)
        {
            Console.WriteLine($"Послідовний алгоритм (n = {n})");
            var seqResult = FibonacciMatrixMult.Fibonacci(n);
            Console.WriteLine($"Паралельний алгоритм (n = {n})");
            var parResult = FibonacciMatrixMultParalleled.Fibonacci(n);
            Console.WriteLine($"Сходяться результати: {seqResult == parResult}\n");
        }
    }

    private static void DurationTimeOfParallelAlgorithm()
    {
        int[] arrayOfN = [5_000_000, 10_000_000, 20_000_000, 40_000_000, 80_000_000, 160_000_000];
        Stopwatch sw;

        Console.WriteLine("\nПаралельний алгоритм (2 потоки)");
        foreach (var n in arrayOfN)
        {
            sw = Stopwatch.StartNew();
            FibonacciMatrixMultParalleled.Fibonacci(n, 2);
            Console.WriteLine($"Час n = {n}: {sw.ElapsedMilliseconds / 1000f:F2}s");
            sw.Restart();
        }

        Console.WriteLine("\nПаралельний алгоритм (4 потоки)");
        foreach (var n in arrayOfN)
        {
            sw = Stopwatch.StartNew();
            FibonacciMatrixMultParalleled.Fibonacci(n);
            Console.WriteLine($"Час n = {n}: {sw.ElapsedMilliseconds / 1000f:F2}s");
            sw.Restart();
        }
    }
    
    private static void DurationTimeOfSequenceAlgorithm()
    {
        int[] arrayOfN = [5_000_000, 10_000_000, 20_000_000, 40_000_000, 80_000_000, 160_000_000];
        Stopwatch sw;
        Console.WriteLine("Послідовний алгоритм");
         foreach (var n in arrayOfN)
         {
             sw = Stopwatch.StartNew();
             FibonacciMatrixMult.Fibonacci(n);
             Console.WriteLine($"Час n = {n}: {sw.ElapsedMilliseconds / 1000f:F2}s");
             sw.Restart();
         }
    }
}

