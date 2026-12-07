namespace LeetCode.P0312;

public class Solution
{
    public static  int MaxCoins(int[] nums)

    {
        //https://leetcode.com/problems/burst-balloons/description/
        if (nums == null || nums.Length == 0) return 0;
        else if (nums.Length == 1) return nums[0];

        List<int> newNums = new List<int>();
        newNums.Add(1);
        newNums.AddRange(new List<int>(nums));
        newNums.Add(1);

        int originalNumCount = newNums.Count - 2;
        (int, int) indexMax = (0, 0);

        for (int i = 1; i < originalNumCount; i++)
        {
            if (newNums[i - 1] * newNums[i + 1] > indexMax.Item2) { indexMax.Item1 = i; indexMax.Item2 = newNums[i - 1] * newNums[i + 1] * newNums[i]; }
        }
        newNums.RemoveAt(indexMax.Item1);
        newNums.RemoveAt(0);
        newNums.RemoveAt(newNums.Count - 1);
        return indexMax.Item2 + MaxCoins(newNums.ToArray());

    }
}
