namespace LeetCode.P0214;

public class Solution
{
    public static  string ShortestPalindrome(string s)
    {
        //https://leetcode.com/problems/shortest-palindrome/description/
        int index = 0;
        while (s.Substring(index + 1).Contains(string.Concat(s.Substring(0, index + 1).Reverse())))

        {
            index++;
        }
        string leftPart = string.Concat(s.Substring(0, index).Reverse());
        string rightPart = s.Substring(index + 1);
        string partToAdd = string.Concat(rightPart.Substring(index).Reverse());
        return partToAdd + s;

    }
}
