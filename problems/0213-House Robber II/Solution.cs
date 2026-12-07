namespace LeetCode.P0213;

public class Solution
{
    public static int Rob(int[] nums)
    {
        List<int> lNums = new List<int>(nums);
        int numLength = lNums.Count;
        int firstMax = lNums
            .Select((value, Index) => new { value, Index })
            .Where(x => x.Index % 2 == 0 && (x.Index + 1) % numLength != 0)
            .Sum(x => x.value);
        int secondMax = lNums
            .Select((value, Index) => new { value, Index })
            .Where(x => x.Index % 2 == 1 && (x.Index + 1) % numLength != 0)
            .Sum(x => x.value);

        return firstMax > secondMax ? firstMax : secondMax;

    }
}
