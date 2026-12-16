namespace LeetCode.P0713;

using System.Collections.Generic;
using System.Linq;
using Xunit;

using Xunit;

public class SubarrayProductTests
{
    [Fact]
    public void Exemple1()
    {
        

        int resultat = Solution.NumSubarrayProductLessThanK  (new[] { 10, 5, 2, 6 }, 100);

        Assert.Equal(8, resultat);
    }

    [Fact]
    public void Exemple2()
    {
      

        int resultat = Solution.NumSubarrayProductLessThanK (new[] { 1, 2, 3 }, 0);

        Assert.Equal(0, resultat);
    }
}