using Common;
using Xunit.Abstractions;

namespace D1_new;

public class UnitTest1: TestBase
{
    public UnitTest1(ITestOutputHelper outputHelper) : base(outputHelper)
    {
    }

    [Fact]
    public void Test1()
    {
        var l = LoadTestFile().Result;
        var result = Calculate1(l);
        Assert.Equal(186276, result);
    }
    
    [Fact]
    public void Test2()
    {
        var l = LoadTestFile().Result;
        var result = Calculate2(l);
        Assert.Equal(193050, result);
    }
    
    [Fact]
    public void TestReal1()
    {
        var l = LoadFile().Result;
        var result = Calculate1(l);
        _outputHelper.WriteLine($"Result: {result}");
        Assert.Equal(294403265, result);
    }
    
    [Fact]
    public void TestReal2()
    {
        var l = LoadFile().Result;
        var result = Calculate2(l);
        _outputHelper.WriteLine($"Result: {result}");
        Assert.Equal(27766011, result);
    }

    static int Calculate1(string[] input)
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

    static int Calculate2(string[] input)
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
        
        var values = dict.OrderBy(x => x.Value).Take(3).Select(x=> x.Key).ToList();
        var result = values[0] * values[1] * values[2];
        return result;
    }
}