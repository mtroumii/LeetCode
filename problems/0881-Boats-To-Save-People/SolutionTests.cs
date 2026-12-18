namespace LeetCode.P0881;

using Xunit;

public class SolutionTests
{
    private readonly Solution _solution = new Solution();

    [Fact]
    public void Example1_ShouldReturn1()
    {
        // 1 bateau (1, 2)
        int result = Solution.NumRescueBoats(new int[] { 1, 2 }, 3);
        Assert.Equal(1, result);
    }

    [Fact]
    public void Example2_ShouldReturn3()
    {
        // 3 bateaux (1, 2), (2) et (3)
        int result = Solution.NumRescueBoats(new int[] { 3, 2, 2, 1 }, 3);
        Assert.Equal(3, result);
    }

    [Fact]
    public void Example3_ShouldReturn4()
    {
        // 4 bateaux (3), (3), (4), (5)
        int result = Solution.NumRescueBoats(new int[] { 3, 5, 3, 4 }, 5);
        Assert.Equal(4, result);
    }
}