namespace Fibonacci;

using System.Numerics;

public struct Matrix
{
    public BigInteger E00, E01, E10, E11;

    public Matrix(BigInteger e00, BigInteger e01, BigInteger e10, BigInteger e11)
    {
        E00 = e00;
        E01 = e01;
        E10 = e10;
        E11 = e11;
    }
}

public static class FibonacciMatrixMult
{
    private static readonly Matrix BaseMatrix = new(1, 1, 1, 0);

    private static Matrix Multiply(Matrix a, Matrix b)
    {
        return new Matrix
        {
            E00 = a.E00 * b.E00 +
                  a.E01 * b.E10,

            E01 = a.E00 * b.E01 +
                  a.E01 * b.E11,

            E10 = a.E10 * b.E00 +
                  a.E11 * b.E10,

            E11 = a.E10 * b.E01 +
                  a.E11 * b.E11
        };
    }

    public static BigInteger Fibonacci(int n)
    {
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

    public static BigInteger[] GetSequence(int n)
    {
        var sequence = new BigInteger[n];

        if (n <= 0)
            return sequence;

        sequence[0] = BigInteger.One;

        if (n == 1)
            return sequence;

        sequence[1] = BigInteger.One;

        for (var i = 3; i <= n; i++)
        {
            sequence[i - 1] = Fibonacci(i);
        }

        return sequence;
    }
}