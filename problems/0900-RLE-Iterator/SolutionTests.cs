using LeetCode.problems._0900_RLE_Iterator;

namespace LeetCode.P0900;

public class SolutionTests
{
    [Fact]
    public void Example1_ReturnsExpectedSequence()
    {
        var it = new RLEIterator(new[] { 3, 8, 0, 9, 2, 5 });

        Assert.Equal(8, it.Next(2));    // reste [8,5,5]
        Assert.Equal(8, it.Next(1));    // reste [5,5]
        Assert.Equal(5, it.Next(1));    // reste [5]
        Assert.Equal(-1, it.Next(2));   // il n'y a qu'un seul terme restant
    }
}
