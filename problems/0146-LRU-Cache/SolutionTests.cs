using static LeetCode.P0146.Solution;

namespace LeetCode.P0146;

public class SolutionTests
{
    [Fact]
    public void Example1()
    {
        var cache = new LRUCache(2);

        cache.Put(1, 1);
        cache.Put(2, 2);
        Assert.Equal(1, cache.Get(1));
        cache.Put(3, 3);                 // évince la clé 2
        Assert.Equal(-1, cache.Get(2));
        cache.Put(4, 4);                 // évince la clé 1
        Assert.Equal(-1, cache.Get(1));
        Assert.Equal(3, cache.Get(3));
        Assert.Equal(4, cache.Get(4));
    }
}
