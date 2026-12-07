namespace LeetCode.P0312;

public class SolutionTests
{
    [Fact]
    public void Example1()
    {
        int[] nums = new int[] { 3, 1, 5, 8 };
        int Result = Solution.MaxCoins(nums);


        Assert.Equal(167, Result) ;
    }







    [Fact]
    public void Example2()
    {
        int[] nums = new int[] { 1, 5 };
        int Result = Solution.MaxCoins(nums);


        Assert.Equal(10, Result);
    }
}
