namespace LeetCode.P0877;

public class Solution
{


  public static   bool StoneGame(int[] piles)
    {
        List<int> lstNumbers = new List<int>(piles);
        int alicePilesCount = 0, bobPilesCount = 0;
        int Turn = 0;
        while (lstNumbers.Count > 0)
        {

            (int, int) Decision = (lstNumbers.First() > lstNumbers.Last()) ? (lstNumbers.First(), 0) : (lstNumbers.Last(), lstNumbers.Count - 1);
            if (Turn == 0)
            {
                alicePilesCount += Decision.Item1;

            }
            else
            {
                bobPilesCount += Decision.Item1;

            }
            Turn++;
            Turn %= 2;
            lstNumbers.RemoveAt(Decision.Item2);
        }
        return alicePilesCount > bobPilesCount;
    }

}
