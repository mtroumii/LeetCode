namespace LeetCode.P0893;

public class SolutionTests
{
    [Fact]
    public void Example1_ReturnsThree()
    {
        var words = new[] { "abcd", "cdab", "cbad", "xyzz", "zzxy", "zzyx" };
        Assert.Equal(3, Solution.NumSpecialEquivGroups(words));
    }

    [Fact]
    public void Example2_ReturnsThree()
    {
        var words = new[] { "abc", "acb", "bac", "bca", "cab", "cba" };
        Assert.Equal(3, Solution.NumSpecialEquivGroups(words));
    }


}
