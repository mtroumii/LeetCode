using LeetCode.problems._0901_Online_Stock_Span;

namespace LeetCode.P0901;

public class SolutionTests
{
    private static int[] Run(params int[] prices)
    {
        var stockSpanner = new StockSpanner();
        var result = new int[prices.Length];
        for (int i = 0; i < prices.Length; i++)
            result[i] = stockSpanner.Next(prices[i]);
        return result;
    }

    // ---- Exemple de l'énoncé ----

    [Fact]
    public void Example1_ReturnsExpectedSpans()
    {
        var stockSpanner = new StockSpanner();

        Assert.Equal(1, stockSpanner.Next(100));
        Assert.Equal(1, stockSpanner.Next(80));
        Assert.Equal(1, stockSpanner.Next(60));
        Assert.Equal(2, stockSpanner.Next(70));
        Assert.Equal(1, stockSpanner.Next(60));
        Assert.Equal(4, stockSpanner.Next(75));   // 75, 60, 70, 60
        Assert.Equal(6, stockSpanner.Next(85));   // 85, 75, 60, 70, 60, 80
    }
}
