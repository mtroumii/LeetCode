namespace LeetCode.P0443;

public class SolutionTests
{
    [Fact]
    public void Example1()
    {
        char[] chars = new char[] { 'a', 'b', 'b', 'b', 'b', 'b', 'b', 'b', 'b', 'b', 'b', 'b', 'b' };
        int Output = Solution.Compress(chars);


        int WhatShouldReturn = 4;
        Assert.Equal(Output, WhatShouldReturn);
    }
}
