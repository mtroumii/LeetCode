namespace LeetCode.P0726;

public class SolutionTests
{
    [Fact]
    public void Example1()
    {
        string formula = "H2O";
        string outputFormula = Solution.CountOfAtoms(formula);

        string rightFormula = "H2O";

        Assert.Equal(outputFormula, rightFormula); 

    }






    [Fact]
    public void Example2()
    {
        string formula = "Mg(OH)2";
        string outputFormula = Solution.CountOfAtoms(formula);

        string rightFormula = "H2MgO2";

        Assert.Equal(outputFormula, rightFormula);

    }
}
