using LeetCode.problems._0895_Maximum_Frequency_Stack;

namespace LeetCode.P0895;

public class SolutionTests
{
    private static FreqStack Build(params int[] values)
    {
        var fs = new FreqStack();
        foreach (int v in values) fs.Push(v);
        return fs;
    }

    private static int[] PopMany(FreqStack fs, int count)
    {
        var result = new int[count];
        for (int i = 0; i < count; i++) result[i] = fs.Pop();
        return result;
    }

    // ---- Exemple de l'énoncé ----

    [Fact]
    public void Example1_ReturnsExpectedSequence()
    {
        var fs = Build(5, 7, 5, 7, 4, 5);
        Assert.Equal(new[] { 5, 7, 5, 4 }, PopMany(fs, 4));
    }

    [Fact]
    public void Example1_StepByStep()
    {
        var fs = Build(5, 7, 5, 7, 4, 5);
        Assert.Equal(5, fs.Pop()); // 5 est le plus fréquent : pile [5,7,5,7,4]
        Assert.Equal(7, fs.Pop()); // 5 et 7 à égalité, 7 est le plus proche du sommet : [5,7,5,4]
        Assert.Equal(5, fs.Pop()); // 5 est le plus fréquent : [5,7,4]
        Assert.Equal(4, fs.Pop()); // tous à 1, 4 est au sommet : [5,7]
    }

}
