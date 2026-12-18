namespace LeetCode.P0890;

using System.Collections.Generic;
using Xunit;

public class SolutionTests
{


    [Fact]
    public void Example1_ShouldReturnMeeAndAqq()
    {
        var words = new string[] { "abc", "deq", "mee", "aqq", "dkd", "ccc" };
        IList<string> result = Solution.FindAndReplacePattern(words, "abb");

        // "ccc" est exclu : a et b seraient associés à la même lettre
        Assert.Equal(new List<string> { "mee", "aqq" }, result);
    }

    [Fact]
    public void Example2_ShouldReturnAllWords()
    {
        var words = new string[] { "a", "b", "c" };
        IList<string> result = Solution.FindAndReplacePattern(words, "a");

        Assert.Equal(new List<string> { "a", "b", "c" }, result);
    }
}
