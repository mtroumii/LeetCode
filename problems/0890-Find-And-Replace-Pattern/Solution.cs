namespace LeetCode.P0890;

public class Solution
{





   public static  IList<string> FindAndReplacePattern(string[] words, string pattern)
    {
         IList<string> result  = new List<string>();
        for (int i = 0; i < words.Length; i++)
        {
            if (MatchPattern(words[i], pattern)) result.Add(words[i]);
            
        }
        return result;
    }













   private static  bool MatchPattern(string str, string pattern)
    {
        if (str.Length != pattern.Length) return false;
        if (str.Length == 0) return true;            // plus rien à comparer : succès

        char s0 = str[0];
        char p0 = pattern[0];

        // s0 doit apparaître aux mêmes positions que p0
        for (int i = 0; i < str.Length; i++)
        {
            if ((str[i] == s0) != (pattern[i] == p0))
                return false;
        }

        // on retire ces lettres des deux côtés et on continue (sous-problème plus petit)
        string newStr = str.Replace(s0.ToString(), "");
        string newPattern = pattern.Replace(p0.ToString(), "");

        return MatchPattern(newStr, newPattern);
    }








  
}
