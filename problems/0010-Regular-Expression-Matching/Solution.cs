namespace LeetCode.P0010;

public class Solution
{
    public static bool IsMatch(string s, string p)
    {
        if (s == p) return true;
        if (p == "") return false;

        if (p[0] == '*')
        {
            // * = rien, OU * absorbe un caractère de s
            return IsMatch(s, p.Substring(1))
                || (s != "" && IsMatch(s.Substring(1), p));
        }

        if (s != "" && (s[0] == p[0] || p[0] == '?'))
        {
            return IsMatch(s.Substring(1), p.Substring(1));
        }

        return false;
    }
}
