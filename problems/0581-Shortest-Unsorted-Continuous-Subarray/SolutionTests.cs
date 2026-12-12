namespace LeetCode.P0581;

public class SolutionTests
{
    [Fact]
    public void Example1()
    {
        int[] nums = new int[] { 2, 6, 4, 8, 10, 9, 15 };
        int output = Solution.FindUnsortedSubarray(nums);
        int WhatshouldReturn = 5;



        Assert.Equal(output, WhatshouldReturn); 
    }




    [Fact]
    public void Example2()
    {
        int[] nums = new int[] { 1, 2, 3, 4 };
        int output = Solution.FindUnsortedSubarray(nums);
        int WhatshouldReturn = 0;



        Assert.Equal(output, WhatshouldReturn);
    }
}
