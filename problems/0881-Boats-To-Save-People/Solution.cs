namespace LeetCode.P0881;

public class Solution
{
  public static   int NumRescueBoats(int[] people, int limit)
    {
        List<int> lstNumbers = new List<int>(people);
        int CurrBoatsWeight = 0;
        int NumberOfBoats = 0;

        while (lstNumbers.Count > 0)
        {
            int Min = lstNumbers.Min();
            if (CurrBoatsWeight + Min <= limit)
            {
                CurrBoatsWeight += Min;
            }
            else
            {
                CurrBoatsWeight = Min;
                NumberOfBoats++;
            }
            lstNumbers.Remove(Min);
        }
        NumberOfBoats++;
        return NumberOfBoats;
    }
}
