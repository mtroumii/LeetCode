using Xunit;
namespace LeetCode.P0269;

public class SolutionTests
{
    [Fact]
    public void Example1()
    {
        string[] words = new string[]
        {
            "z", "o"
        };

        string result = AlienDictionary.foreignDictionary(words);

        Assert.Equal("zo", result);
    }


    [Fact]
    public void Example2()
    {
        string[] words = new string[]
        {
            "hrn",
            "hrf",
            "er",
            "enn",
            "rfnn"
        };

        string result = AlienDictionary.foreignDictionary(words);

        Assert.Equal("hernf", result);
    }

}
