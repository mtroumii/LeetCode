namespace LeetCode.P0214;

public class SolutionTests
{
    [Fact]
    public void Example1()
    {
        string s = "aacecaaa";
        string result = Solution.ShortestPalindrome(s);


        Assert.Equal("aaacecaaa", result); 
    }






    [Fact]
    public void Example2()
    {
        string s = "abcd";
        string result = Solution.ShortestPalindrome(s);


        Assert.Equal("dcbabcd", result);
    }
}
