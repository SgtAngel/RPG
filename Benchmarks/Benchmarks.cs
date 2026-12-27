//Benchmarks.cs
using BenchmarkDotNet.Attributes;

public class Benchmarks
{
    // private readonly int[] _numbers = [.. Enumerable.Range(1, 1000000)];

    [Benchmark]
    public void AddAbs()
    {
        float addon = 0.3f;
        float sum = 0f;
        int tmp = 0;
        for (int i = 0; i < 1_000_000; i++)
        {
            sum -= addon;

            if (Math.Abs(sum) >= 1)
            {
                tmp += (int)sum;
                sum -= tmp;
                tmp = 0;
            }
        }
    }

    [Benchmark]
    public void AddOr()
    {
        float addon = 0.3f;
        float sum = 0f;
        int tmp = 0;
        for (int i = 0; i < 1_000_000; i++)
        {
            sum -= addon;

            if (sum >= 1 || sum <= -1)
            {
                tmp += (int)sum;
                sum -= tmp;
                tmp = 0;
            }
        }
    }
}