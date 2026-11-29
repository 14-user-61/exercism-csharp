using System;

public static class Grains
{
    public static ulong Square(int n)
    {
        if (n < 1 || n > 64)
        {
            throw new ArgumentOutOfRangeException(nameof(n), "Square must be between 1 and 64.");
        }

        ulong grains = 1;

        for (int i = 1; i < n; i++)
        {
            grains = grains * 2;
        }

        return grains;
    }

    public static ulong Total()
    {
        ulong totalGrains = 0;

        for (int i = 1; i <= 64; i++)
        {
            totalGrains = totalGrains + Square(i);
        }

        return totalGrains;
    }
}