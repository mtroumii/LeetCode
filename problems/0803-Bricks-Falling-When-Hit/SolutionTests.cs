namespace LeetCode.P0803;

using Xunit;

public class HitBricksTests
{
    private readonly Solution _solution = new Solution();

    [Fact]
    public void HitBricks_Example1_Returns2()
    {
        int[][] grid = { new[] { 1, 0, 0, 0 }, new[] { 1, 1, 1, 0 } };
        int[][] hits = { new[] { 1, 0 } };

        Assert.Equal(new[] { 2 }, Solution.HitBricks(grid, hits));
    }

    [Fact]
    public void HitBricks_Example2_ReturnsZeros()
    {
        int[][] grid = { new[] { 1, 0, 0, 0 }, new[] { 1, 1, 0, 0 } };
        int[][] hits = { new[] { 1, 1 }, new[] { 1, 0 } };

        Assert.Equal(new[] { 0, 0 }, Solution.HitBricks(grid, hits));
    }

    [Fact]
    public void HitBricks_EmptyCell_Returns0()
    {
        int[][] grid = { new[] { 1, 0 }, new[] { 0, 0 } };
        int[][] hits = { new[] { 1, 1 } };

        Assert.Equal(new[] { 0 }, Solution.HitBricks(grid, hits));
    }

    [Fact]
    public void HitBricks_TopOfColumn_DropsAllBelow()
    {
        int[][] grid = { new[] { 1 }, new[] { 1 }, new[] { 1 } };
        int[][] hits = { new[] { 0, 0 } };

        Assert.Equal(new[] { 2 }, Solution.HitBricks(grid, hits));
    }

    [Fact]
    public void HitBricks_OtherSupport_NothingFalls()
    {
        int[][] grid = { new[] { 1, 1 }, new[] { 1, 1 } };
        int[][] hits = { new[] { 0, 0 } };

        Assert.Equal(new[] { 0 }, Solution.HitBricks(grid, hits));
    }

    [Fact]
    public void HitBricks_AlreadyFallenBrick_Returns0()
    {
        int[][] grid = { new[] { 1 }, new[] { 1 }, new[] { 1 } };
        int[][] hits = { new[] { 0, 0 }, new[] { 1, 0 } };

        Assert.Equal(new[] { 2, 0 }, Solution.HitBricks(grid, hits));
    }
}