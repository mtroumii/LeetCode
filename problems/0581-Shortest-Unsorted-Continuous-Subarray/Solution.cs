namespace LeetCode.P0581;

public class Solution
{


    private static bool IsSorted(List<int> prefix, List<int> intermediere, List<int> suffix)
    {
        var l = new List<int>(prefix);
        l.AddRange(intermediere);
        l.AddRange(suffix);

        for (int i = 1; i < l.Count; i++)
            if (l[i - 1] > l[i]) return false;

        return true;
    }
    public static int FindUnsortedSubarray(int[] nums)
    {
        List<int> lstNums = new List<int>(nums);              // était vide : new List<int>()
        List<int> potentielNumber = new List<int>();
       
        if (IsSorted(new List<int>(), nums.ToList(), new List<int>())) return 0; 

        for (int i = 0; i < nums.Length; i++)
        {
            for (int j = i; j < nums.Length; j++)
            {
                if (IsSorted(
                        lstNums.Take(i).ToList(),                                        // [0 .. i-1]
                        lstNums.Skip(i).Take(j - i + 1).OrderBy(x => x).ToList(),        // [i .. j], trié
                        lstNums.Skip(j + 1).ToList()))                                   // [j+1 .. fin]
                {
                    potentielNumber.Add(j - i + 1);
                }
            }
        }
        return potentielNumber.Min();
    }

}
