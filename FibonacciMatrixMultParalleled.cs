using System.Numerics;

namespace Fibonacci;

public static class FibonacciMatrixMultParalleled
{
    private static readonly Matrix BaseMatrix = new(1, 1, 1, 0);
    private static ParallelOptions options;

    private static Matrix Multiply(Matrix a, Matrix b)
    {
        BigInteger e00 = default, e01 = default, e10 = default, e11 = default;
        Parallel.Invoke(options,
            () => e00 = a.E00 * b.E00 +
                        a.E01 * b.E10,
            () => e01 = a.E00 * b.E01 +
                        a.E01 * b.E11,
            () => e10 = a.E10 * b.E00 +
                        a.E11 * b.E10,
            () => e11 = a.E10 * b.E01 +
                        a.E11 * b.E11
        );

        return new Matrix
        {
            E00 = e00,
            E01 = e01,
            E10 = e10,
            E11 = e11
        };
    }

    public static BigInteger Fibonacci(int n, int threads = 4)
    {
        options = new ParallelOptions
        {
            MaxDegreeOfParallelism = threads
        };
        switch (n)
        {
            case 0:
                return 0;
            case 1:
                return 1;
            default:
            {
                var result = Power(n - 1);
                return result.E00;
            }
        }
    }

    private static Matrix Power(int n)
    {
        if (n == 1)
            return BaseMatrix;

        if (n % 2 == 0)
        {
            var half = Power(n / 2);
            return Multiply(half, half);
        }

        var m = Power(n / 2);
        return Multiply(Multiply(m, m), BaseMatrix);
    }
}