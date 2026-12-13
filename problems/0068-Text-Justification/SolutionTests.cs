namespace LeetCode.P0068;

public class SolutionTests
{
    [Fact]
    public void Example1()
    {
        string[] words = new string[] { "This", "is", "an", "example", "of", "text", "justification." };
        int maxWidth = 16;

        List<string> Result = Solution.FullJustify(words, maxWidth);



        List<string> TrueResult = new List<string>
        {

   "This    is    an",
   "example  of text",
   "justification.  "


        }; 


        Assert.Equal(TrueResult,Result ); 
    }








    [Fact]
    public void Example2()
    {
        string[] words = new string[] { "What", "must", "be", "acknowledgment", "shall", "be" };
        int maxWidth = 16;

        List<string> Result = Solution.FullJustify(words, maxWidth);



        List<string> TrueResult = new List<string>
        {

 "What   must   be",
  "acknowledgment  ",
  "shall be        "

        };


        Assert.Equal(TrueResult, Result);
    }
}
