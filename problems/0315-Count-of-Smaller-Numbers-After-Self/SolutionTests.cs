namespace LeetCode.P0315;

public class SolutionTests
{
    [Fact]
    public void Example1()

    {
        int[] nums = new int[] { 5, 2, 6, 1 };
        List<int> returnedResult = Solution.CountSmaller(nums);


        List<int> whatShouldReturn = new List<int>
        {
            2 , 2,1, 0
        }; 
    }


    [Fact]
    public void Example2()

    {
        int[] nums = new int[] { -1, -1 };
        List<int> returnedResult = Solution.CountSmaller(nums);


        List<int> whatShouldReturn = new List<int>
        {
           0, 0
        };
    }

}
