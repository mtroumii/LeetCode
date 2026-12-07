namespace LeetCode.P0213;

public class SolutionTests
{
    [Fact]
    public void Example1()
    {
        int[] nums = new int[] { 2, 3, 2 };
        int Result = Solution.Rob(nums); 
        

        Assert.Equal(3, Result);
        


    }


    [Fact]
    public void Example2()
    {
        int[] nums = new int[] { 1, 2, 3, 1 };
        int Result = Solution.Rob(nums);


        Assert.Equal(4, Result);



    }




    //[Fact]
    //public void Example3()
    //{
    //    int[] nums = new int[] { 1, 2, 3 };
    //    int Result = Solution.Rob(nums);


    //    Assert.Equal(3, Result);



    //}
}
