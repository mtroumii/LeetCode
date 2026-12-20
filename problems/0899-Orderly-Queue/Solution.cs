namespace LeetCode.P0899;

public class Solution
{
  public static   string OrderlyQueue(string s, int k)
    {
        string currentString = s;
        string MinStringAchieved = s;

     
        HashSet<string> visited = new HashSet<string> { s };
        Queue<string> toExplore = new Queue<string>();
        toExplore.Enqueue(s);

        while (canBeMoreOptimised(MinStringAchieved) && toExplore.Count > 0)
        {
            currentString = toExplore.Dequeue();

            for (int i = 0; i < Math.Min(k, currentString.Length); i++)
            {
                char tempChar = currentString[i];
                string nextString = currentString.Remove(i, 1);
                nextString += tempChar;

                if (visited.Add(nextString)) toExplore.Enqueue(nextString);
                if (isLessThan(nextString, MinStringAchieved)) MinStringAchieved = nextString;
            }
        }

        return MinStringAchieved;
    }

  
    private static  bool canBeMoreOptimised(string s)
    {
        SortedDictionary<char, int> keyValuePairs = new SortedDictionary<char, int>();
        foreach (char c in s)
        {
            if (keyValuePairs.ContainsKey(c)) keyValuePairs[c]++;
            else keyValuePairs.Add(c, 1);
        }
        string shouldBe = "";
        foreach (var key_value in keyValuePairs)
        {
            shouldBe += new string(key_value.Key, key_value.Value);
        }
        return s != shouldBe;
    }

  private static   bool isBigger(string a, string b) => string.Compare(a, b, StringComparison.Ordinal) > 0;
   private static  bool isLessThan(string a, string b) => string.Compare(a, b, StringComparison.Ordinal) < 0;

}
