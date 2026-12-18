namespace LeetCode.P0877;

using Xunit;

public class SolutionTests
{


    [Fact]
    public void Example1_ShouldReturnTrue()
    {
        // Alice prend le premier 5 et gagne
        bool result = Solution.StoneGame(new int[] { 5, 3, 4, 5 });
        Assert.True(result);
    }

    [Fact]
    public void Example2_ShouldReturnTrue()
    {
        bool result = Solution.StoneGame(new int[] { 3, 7, 2, 3 });
        Assert.True(result);
    }
}
