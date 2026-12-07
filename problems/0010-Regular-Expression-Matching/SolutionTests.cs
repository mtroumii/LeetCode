namespace LeetCode.P0010;

public class SolutionTests
{
    [Fact]
    public void Example1()
    {
        string s = "aa";
        string p = "a";


        bool Result = Solution.IsMatch(s, p);
        Assert.False(Result); 
    }







    [Fact]
    public void Example2()
    {
        string s = "aa";
        string p = "a*";

        bool Result = Solution.IsMatch(s, p);
        Assert.True(Result);
    }



    //[Fact]
    //public void Example3()
    //{
    //    string s = "ab";
    //    string p = ".*";

    //    bool Result = Solution.IsMatch(s, p);
    //    Assert.True(Result);
    //}
}
