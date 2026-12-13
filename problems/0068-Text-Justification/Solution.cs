namespace LeetCode.P0068;

public class Solution
{
    private static string RedimenstionnerString(string str, int MaxWidth)
    {
        string[] words = str.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        int CountOfWord = words.Length;

        // Un seul mot : compléter à droite
        if (CountOfWord == 1) return words[0].PadRight(MaxWidth);

        int TotalSpaces = MaxWidth - words.Sum(w => w.Length);
        int ToAddPerBlock = TotalSpaces / (CountOfWord - 1);
        int Extra = TotalSpaces % (CountOfWord - 1);

        Queue<string> qWords = new Queue<string>(words);
        string Res = qWords.Dequeue();

        while (qWords.Count > 0)
        {
            int spaces = ToAddPerBlock;
            if (Extra > 0)
            {
                spaces++;
                Extra--;
            }
            Res += new string(' ', spaces);
            Res += qWords.Dequeue();
        }

        return Res;
    }

    public static List<string> FullJustify(string[] words, int maxWidth)
    {
        List<string> JustifiedText = new List<string>();
        List<string> resJustifiedText = new List<string>();
        string CurrentText = "";

        foreach (string word in words)
        {
            if (CurrentText == "")
            {
                CurrentText = word;
            }
            else if (CurrentText.Length + 1 + word.Length <= maxWidth)
            {
                CurrentText += " " + word;
            }
            else
            {
                JustifiedText.Add(CurrentText);
                CurrentText = word;
            }
        }
        if (CurrentText != "") JustifiedText.Add(CurrentText);

        // Toutes les lignes sauf la dernière sont justifiées
        for (int i = 0; i < JustifiedText.Count - 1; i++)
        {
            resJustifiedText.Add(RedimenstionnerString(JustifiedText[i], maxWidth));
        }

        // Dernière ligne : alignée à gauche
        if (JustifiedText.Count > 0)
        {
            resJustifiedText.Add(JustifiedText[JustifiedText.Count - 1].PadRight(maxWidth));
        }

        return resJustifiedText;
    }
}
