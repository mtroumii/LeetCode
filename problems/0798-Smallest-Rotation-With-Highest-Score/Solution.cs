namespace LeetCode.P0798;

public class Solution
{




    public static int BestRotation(int[] nums)
    {
        int Smallest_K = 0;
        int GreatEvaluate = Evaluate(nums);
        int CurrentRotateLength = 0;
        while (CurrentRotateLength < nums.Count())
        {
            RotateBy1(ref nums);
            CurrentRotateLength++;
            if (Evaluate(nums) > GreatEvaluate) { Smallest_K = CurrentRotateLength; GreatEvaluate = Evaluate(nums); }

        }
        return Smallest_K;
    }


    private  static   void RotateBy1(ref int[] nums)
    {
        int Last = nums[0];
        for (int i = 0; i < nums.Count() - 1; i++)
        {
            nums[i] = nums[i + 1];
        }
        nums[nums.Count() - 1] = Last;
    }


       private static    int Evaluate(int[] nums)
    {
        int Res = 0;
        for (int i = 0; i < nums.Count(); i++)
        {
            if (nums[i] <= i) Res++;
        }
        return Res;
    }
}