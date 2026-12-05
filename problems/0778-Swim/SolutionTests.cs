namespace LeetCode.P0778;

public class SolutionTests
{
    [Fact]
    public void Example1()
    {
        int[][] grid = new int[][] { new int[] { 0, 2 }, new int[] { 1, 3 } };


        int Result = Solution.SwimInWater(grid);


        Assert.Equal(3, Result);  ;
    }


    [Fact]
    public void Example2()
    {
        int[][] grid = new int[][] { new int[] { 0, 1, 2, 3, 4 }, new int[] { 24, 23, 22, 21, 5 }, new int[] { 12, 13, 14, 15, 16 }, new int[] { 11, 17, 18, 19, 20 }, new int[] { 10, 9, 8, 7, 6 } };


        int Result = Solution.SwimInWater(grid);


        Assert.Equal(16, Result); ;
    }
}
