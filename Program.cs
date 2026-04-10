using System.Diagnostics;
using System.Numerics;
using System.Text;
using Fibonacci;

// Console.WriteLine("1 - часові заміри послідовного алгоритму n-го члена");
class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine("1 - часові заміри послідовного алгоритму n-го члена");
        Console.WriteLine("2 - часові заміри паралельного алгоритму n-го члена");
        Console.WriteLine("3 - перевірка роботи послідовного алгоритму n-го члена");
        Console.WriteLine("4 - перевірка роботи паралельного алгоритму n-го члена");
        Console.WriteLine("5 - часові заміри послідовного алгоритму послідовності");
        Console.WriteLine("6 - часові заміри паралельного алгоритму послідовності");
        Console.WriteLine("7 - перевірка роботи послідовного алгоритму послідовності");
        Console.WriteLine("8 - перевірка роботи паралельного алгоритму послідовності");
        Console.WriteLine("Інше число - прогрів");
        Console.WriteLine("Введіть вибір: ");
        var choice = Console.ReadLine();
        switch (choice)
        {
            case "1":
                DurationTimeOfSequenceAlgorithmOfMember();
                break;
            case "2":
                DurationTimeOfParallelAlgorithmOfMember();
                break;
            case "3":
                CheckSequenceAlgorithmOfMember();
                break;
            case "4":
                CheckParallelAlgorithmOfMember();
                break;
            case "5":
                DurationTimeOfSequenceAlgorithmOfFibonacciSequence();
                break;
            case "6":
                DurationTimeOfParallelAlgorithmOfFibonacciSequence();
                break;
            case "7":
                CheckSequenceAlgorithmOfFibonacciSequence();
                break;
            case "8":
                CheckParallelAlgorithmOfFibonacciSequence();
                break;
            default:
                WarmUp();
                break;
        }
    }

    private static void WarmUp()
    {
        int[] testValues = [5_000_000, 10_000_000];
        Console.WriteLine("Прогрівається...");
        foreach (var n in testValues)
        {
            FibonacciMatrixMult.Fibonacci(n);
            FibonacciMatrixMultParalleled.Fibonacci(n, true, 2);
            FibonacciMatrixMultParalleled.Fibonacci(n);
        }

        Console.WriteLine("Прогріто");
    }

    # region Algorithms of n member of sequence

    private static void CheckSequenceAlgorithmOfMember()
    {
        Console.WriteLine("Послідовний алгоритм:");
        for (var i = 1; i <= 10; i++)
        {
            Console.WriteLine($"F({i}) = {FibonacciMatrixMult.Fibonacci(i)}");
        }
    }

    private static void CheckParallelAlgorithmOfMember()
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

    private static void DurationTimeOfParallelAlgorithmOfMember()
    {
        int[] arrayOfN = [5_000_000, 10_000_000, 20_000_000, 40_000_000, 80_000_000, 160_000_000];
        Stopwatch sw;
        Console.WriteLine("\nПаралельний алгоритм (звичайний, 2 потоки)");
        foreach (var n in arrayOfN)
        {
            sw = Stopwatch.StartNew();
            FibonacciMatrixMultParalleled.Fibonacci(n, false, 2);
            Console.WriteLine($"Час n = {n}: {sw.ElapsedMilliseconds / 1000f:F2}s");
            sw.Restart();
        }

        Console.WriteLine("\nПаралельний алгоритм (звичайний, 4 потоки)");
        foreach (var n in arrayOfN)
        {
            sw = Stopwatch.StartNew();
            FibonacciMatrixMultParalleled.Fibonacci(n, false, 4);
            Console.WriteLine($"Час n = {n}: {sw.ElapsedMilliseconds / 1000f:F2}s");
            sw.Restart();
        }

        Console.WriteLine("\nПаралельний алгоритм (деталізований, 2 потоки)");
        foreach (var n in arrayOfN)
        {
            sw = Stopwatch.StartNew();
            FibonacciMatrixMultParalleled.Fibonacci(n, true, 2);
            Console.WriteLine($"Час n = {n}: {sw.ElapsedMilliseconds / 1000f:F2}s");
            sw.Restart();
        }

        Console.WriteLine("\nПаралельний алгоритм (деталізований, 4 потоки)");
        foreach (var n in arrayOfN)
        {
            sw = Stopwatch.StartNew();
            FibonacciMatrixMultParalleled.Fibonacci(n, true, 4);
            Console.WriteLine($"Час n = {n}: {sw.ElapsedMilliseconds / 1000f:F2}s");
            sw.Restart();
        }
    }

    private static void DurationTimeOfSequenceAlgorithmOfMember()
    {
        int[] arrayOfN = [5_000_000, 10_000_000, 20_000_000, 40_000_000, 80_000_000, 160_000_000];
        Console.WriteLine("Послідовний алгоритм");
        foreach (var n in arrayOfN)
        {
            var sw = Stopwatch.StartNew();
            FibonacciMatrixMult.Fibonacci(n);
            Console.WriteLine($"Час n = {n}: {sw.ElapsedMilliseconds / 1000f:F2}s");
            sw.Restart();
        }
    }

    # endregion

    # region Algorithms of sequence

    private static void CountErrors(BigInteger[] seqSeq, BigInteger[] parSeq)
    {
        var errors = seqSeq.Where((t, i) => t != parSeq[i]).Count();
        Console.WriteLine($"Розбіжностей: {errors}");
    }

    private static void CheckSequenceAlgorithmOfFibonacciSequence()
    {
        Console.WriteLine("Послідовний алгоритм обчислення послідовності:");
        var seq = FibonacciMatrixMult.GetSequence(10);
        for (var i = 0; i < seq.Length; i++)
        {
            Console.WriteLine($"F({i + 1}) = {seq[i]}");
        }
    }

    private static void CheckParallelAlgorithmOfFibonacciSequence()
    {
        int[] arrayOfN = [40_000, 70_000];

        foreach (var n in arrayOfN)
        {
            Console.WriteLine($"Послідовний алгоритм (n = {n})");
            var seqResult = FibonacciMatrixMult.GetSequence(n);
            Console.WriteLine($"Паралельний алгоритм (n = {n})");
            var parResult = FibonacciMatrixMultParalleled.GetSequence(n);
            CountErrors(seqResult, parResult);
        }
    }

    private static void DurationTimeOfSequenceAlgorithmOfFibonacciSequence()
    {
        int[] arrayOfN = [10_000, 40_000, 70_000, 100_000, 130_000, 160_000];
        Console.WriteLine("Послідовний алгоритм");
        foreach (var n in arrayOfN)
        {
            var sw = Stopwatch.StartNew();
            FibonacciMatrixMult.GetSequence(n);
            Console.WriteLine($"Час n = {n}: {sw.ElapsedMilliseconds / 1000f:F2}s");
            sw.Restart();
        }
    }

    private static void DurationTimeOfParallelAlgorithmOfFibonacciSequence()
    {
        int[] arrayOfN = [10_000, 40_000, 70_000, 100_000, 130_000, 160_000];

        Stopwatch sw;
        Console.WriteLine("\nПаралельний алгоритм (2 потоки)");
        foreach (var n in arrayOfN)
        {
            sw = Stopwatch.StartNew();
            FibonacciMatrixMultParalleled.GetSequence(n, 2);
            Console.WriteLine($"Час n = {n}: {sw.ElapsedMilliseconds / 1000f:F2}s");
            sw.Restart();
        }

        Console.WriteLine("\nПаралельний алгоритм (4 потоки)");
        foreach (var n in arrayOfN)
        {
            sw = Stopwatch.StartNew();
            FibonacciMatrixMultParalleled.GetSequence(n, 4);
            Console.WriteLine($"Час n = {n}: {sw.ElapsedMilliseconds / 1000f:F2}s");
            sw.Restart();
        }

        Console.WriteLine("\nПаралельний алгоритм (12 потоків)");
        foreach (var n in arrayOfN)
        {
            sw = Stopwatch.StartNew();
            FibonacciMatrixMultParalleled.GetSequence(n, 12);
            Console.WriteLine($"Час n = {n}: {sw.ElapsedMilliseconds / 1000f:F2}s");
            sw.Restart();
        }
    }

    # endregion
}