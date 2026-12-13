using System.Data;

namespace LeetCode.P0443;

public class Solution
{

    public static int Compress(char[] chars)
    {
        string res = "";
        int CurrCharfrequence = 0;
        char CurrentChar = chars[0];

        foreach (char c in chars)
        {
            if (CurrentChar == c)
            {
                CurrCharfrequence++;
            }
            else
            {
                res += CurrentChar;
                if (CurrCharfrequence > 1) res += CurrCharfrequence.ToString();
                CurrentChar = c;         // manquait
                CurrCharfrequence = 1;   // 1 et non 0
            }
        }

        // Ajouter le dernier groupe (manquait)
        res += CurrentChar;
        if (CurrCharfrequence > 1) res += CurrCharfrequence.ToString();

        // Écrire le résultat dans le tableau
        res.CopyTo(0, chars, 0, res.Length);

        return res.Length;
    }


}
