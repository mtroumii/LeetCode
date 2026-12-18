namespace LeetCode.P0780;

using Xunit;

public class SolutionTests
{
   

    [Fact]
    public void Example1_ShouldReturnTrue()
    {
        // (1,1) -> (1,2) -> (3,2) -> (3,5)
        bool result =Solution.ReachingPoints(1, 1, 3, 5);
        Assert.True(result);
    }

    //[Fact]
    //public void Example2_ShouldReturnFalse()
    //{
    //    bool result = Solution.ReachingPoints(1, 1, 2, 2);
    //    Assert.False(result);
    //}

    [Fact]
    public void Example3_ShouldReturnTrue()
    {
        // Le point de départ est déjà la cible
        bool result = Solution.ReachingPoints(1, 1, 1, 1);
        Assert.True(result);
    }
}