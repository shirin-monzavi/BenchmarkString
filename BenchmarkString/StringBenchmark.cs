using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using System.Text;

namespace BenchmarkString;

[Orderer(SummaryOrderPolicy.FastestToSlowest)]
public class StringBenchmark
{
    private const int N = 10000;

    [Benchmark]
    public string StringConcatenation()
    {
        string result = "";
        for (int i = 0; i < N; i++)
        {
            result += "a";
        }
        return result;
    }

    [Benchmark]
    public string StringBuilderAppend()
    {
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < N; i++)
        {
            sb.Append("a");
        }
        return sb.ToString();
    }

    [Benchmark]
    public string StringBuilderWithCapacity()
    {
        StringBuilder sb = new StringBuilder(N);
        for (int i = 0; i < N; i++)
        {
            sb.Append("a");
        }
        return sb.ToString();
    }
}

