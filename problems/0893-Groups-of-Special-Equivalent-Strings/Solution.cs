using LeetCode.problems._0893_Groups_of_Special_Equivalent_Strings;

namespace LeetCode.P0893;

public class Solution
{
    public static int NumSpecialEquivGroups(string[] words)
    {
        List<string> lstWord = new List<string>(words);
        string curString = words[0];
        int groupCount = 0;

        while (lstWord.Count > 0)
        {
            HashSet<string> currSet = new HashSet<string>();
            foreach (string s in lstWord)
            {
                if ((new StrPr(curString)).CanBeReached(new StrPr(s))) currSet.Add(s);
            }

            groupCount++;
            lstWord.RemoveAll(currSet.Contains);
            if (lstWord.Count > 0) curString = lstWord[0];
        }

        return groupCount;
    }

}
