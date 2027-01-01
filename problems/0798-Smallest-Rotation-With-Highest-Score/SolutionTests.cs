namespace LeetCode.P0798;

using Xunit;

public class SolutionTests
{
    [Fact]
    public void BestRotation_Example1_Returns3()
    {
        int[] nums = { 2, 3, 1, 4, 0 };

        int result =Solution.BestRotation(nums);

        Assert.Equal(3, result);
    }

    [Fact]
    public void BestRotation_Example2_Returns0()
    {
        int[] nums = { 1, 3, 0, 2, 4 };

        int result = Solution.BestRotation(nums);

        Assert.Equal(0, result);
    }
}