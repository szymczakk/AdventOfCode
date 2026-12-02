using Common;
using Xunit.Abstractions;

namespace D1_new;

public class UnitTest1: TestBase
{
    public UnitTest1(ITestOutputHelper outputHelper) : base(outputHelper)
    {
    }

    [Fact]
    public void Test()
    {
        var l = LoadTestFile().Result;
        var result = Calculate(l);
        Assert.Equal(186276, result);
    }
    
    [Fact]
    public void TestReal()
    {
        var l = LoadFile().Result;
        var result = Calculate(l);
        _outputHelper.WriteLine($"Result: {result}");
        Assert.Equal(294403265, result);
    }

    static int Calculate(string[] input)
    {
        var dict = new Dictionary<int, int>();
        foreach (var line in input)
        {
            var number = int.Parse(line);
            if (!dict.TryAdd(number, 1))
            {
                dict[number]++;
            }
        }
        
        var values = dict.OrderByDescending(x => x.Value).Take(3).Select(x=> x.Key).ToList();
        var result = values[0] * values[1] * values[2];
        return result;
    }
}