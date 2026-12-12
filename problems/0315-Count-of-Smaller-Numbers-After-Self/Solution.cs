namespace LeetCode.P0315;

public class Solution
{
  public static   List<int> CountSmaller(int[] nums)
    {
        var res = new List<int>();
        for (int i = 0; i < nums.Length; i++)
        {
            // éléments à droite de i, strictement plus petits que nums[i]
            int count = nums.Skip(i + 1).Count(n => n < nums[i]);
            res.Add(count);
        }
        return res;
    }
}
