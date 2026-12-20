namespace LeetCode.P0899;

public class SolutionTests
{
    [Fact]
    public void Example1_cba_k1_ReturnsAcb()
          => Assert.Equal("acb", Solution.OrderlyQueue("cba", 1));

    [Fact]
    public void Example2_baaca_k3_ReturnsAaabc()
        => Assert.Equal("aaabc", Solution.OrderlyQueue("baaca", 3));

}
