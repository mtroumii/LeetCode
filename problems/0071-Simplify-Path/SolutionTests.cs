namespace LeetCode.P0071;

public class SolutionTests
{
    [Fact]
    public void Example1()
    {
        string path = "/home/";
        string Result = Solution.SimplifyPath(path);

        Assert.Equal("/home", Result); 
    }





    [Fact]
    public void Example2()
    {
        string path = "/home//foo/";
        string Result = Solution.SimplifyPath(path);

        Assert.Equal("/home/foo", Result);
    }



    [Fact]
    public void Example3()
    {
        string path = "/home/user/Documents/../Pictures";
        string Result = Solution.SimplifyPath(path);

        Assert.Equal("/home/user/Pictures", Result);
    }
}
