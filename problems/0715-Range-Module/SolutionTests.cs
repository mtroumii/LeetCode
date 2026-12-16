namespace LeetCode.P0715;

public class SolutionTests
{
    [Fact]
    
    public void Exemple_AddRemoveQuery()
    {
        var module = new RangeModule();

        module.AddRange(10, 20);      // [10,20)
        module.RemoveRange(14, 16);   // [10,14) [16,20)

        Assert.True(module.QueryRange(10, 14));
        Assert.False(module.QueryRange(13, 15));
        Assert.True(module.QueryRange(16, 17));
    }
}
