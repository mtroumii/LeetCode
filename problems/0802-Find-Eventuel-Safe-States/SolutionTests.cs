namespace LeetCode.P0802;

using Xunit;

public class SolutionTests
{
    private readonly Solution _solution = new Solution();

    [Fact]
    public void EventualSafeNodes_Example1_Returns2456()
    {
        int[][] graph =
        {
            new[] { 1, 2 }, new[] { 2, 3 }, new[] { 5 }, new[] { 0 },
            new[] { 5 }, new int[0], new int[0]
        };

        Assert.Equal(new[] { 2, 4, 5, 6 }, Solution.EventualSafeNodes(graph));
    }

    [Fact]
    public void EventualSafeNodes_Example2_Returns4()
    {
        int[][] graph =
        {
            new[] { 1, 2, 3, 4 }, new[] { 1, 2 }, new[] { 3, 4 },
            new[] { 0, 4 }, new int[0]
        };

        Assert.Equal(new[] { 4 }, Solution.EventualSafeNodes(graph));
    }

    [Fact]
    public void EventualSafeNodes_Cycle_ReturnsEmpty()
    {
        int[][] graph = { new[] { 1 }, new[] { 0 } };

        Assert.Empty(Solution.EventualSafeNodes(graph));
    }

    [Fact]
    public void EventualSafeNodes_SelfLoop_ExcludesNode()
    {
        int[][] graph = { new[] { 0 }, new int[0] };

        Assert.Equal(new[] { 1 }, Solution.EventualSafeNodes(graph));
    }

    [Fact]
    public void EventualSafeNodes_Chain_ReturnsAllNodes()
    {
        int[][] graph = { new[] { 1 }, new[] { 2 }, new int[0] };

        Assert.Equal(new[] { 0, 1, 2 }, Solution.EventualSafeNodes(graph));
    }
}