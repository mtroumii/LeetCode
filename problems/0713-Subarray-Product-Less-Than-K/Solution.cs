namespace LeetCode.P0713;

public class Solution

{

    public static int NumSubarrayProductLessThanK(int[] nums, int k)
    {
        int product; 
        int CountOf = 0;
        for (int i = 0; i < nums.Count(); i++)
        {
            product = 1;
            for (int j = i; j < nums.Count(); j++)
            {
                product *= nums[j];
                if (product <  k) CountOf++;
            }
           
        }
        return CountOf;

    }
}
