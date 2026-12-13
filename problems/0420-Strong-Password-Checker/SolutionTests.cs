namespace LeetCode.P0420;

public class SolutionTests
{
    [Fact]
    public void Example1()
    {
        string password = "aA1";
        int Output = Solution.StrongPasswordChecker(password);

        int WhatShouldGive = 3;
        Assert.Equal(Output, WhatShouldGive);
    }
}
