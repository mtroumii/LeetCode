using System.Diagnostics;
using System.Text;

namespace LeetCode.P0269;

public class AlienDictionary
{

    
    public static string foreignDictionary(string[] words)
    {
        List<(char, char)> relations = new List<(char, char)>();
        //We Will Create Relation Between Words
        for (int i = 0; i < words.Length - 1; i++)
        {
            relations.Add(getInequalite(words[i], words[i + 1]));
        }
        List<char> potentielChars = GetDistinctChars(words);
        return string.Concat(OrdonnerCaracteres(relations, potentielChars).Reverse());
    }




    private static  List<char> GetDistinctChars(string[] words) =>
  words.SelectMany(w => w).Distinct().ToList();

    private  static  string OrdonnerCaracteres(List<(char, char)> relations, List<char> potentielChar)
    {
        var res = new StringBuilder();
        var restants = new List<char>(potentielChar);   // copie pour ne pas modifier l'original
        var rels = new List<(char, char)>(relations);

        while (restants.Count > 0)
        {
            // un caractère qui n'a plus de prédécesseur
            char c = restants.FirstOrDefault(x => !rels.Any(t => t.Item1 == x));

            // FirstOrDefault renvoie '\0' si rien n'est trouvé : cycle ou relations incohérentes
            if (c == '\0')
                throw new InvalidOperationException("Cycle détecté, aucun ordre possible.");

            res.Append(c);
            restants.Remove(c);
            rels.RemoveAll(t => t.Item2 == c);   // on retire les relations qui partaient de c
        }

        return res.ToString();
    }


    private static  (char, char) getInequalite(string s1, string s2)
    {

        (char, char) alienEneqaulite = (' ', ' ');
        if (s1 == "" || s2 == "") return alienEneqaulite;

        //The Result Assume That alienEnequalite.Item1 < alienEnequalite.Item2 
        if (s1[0] == s2[0]) return getInequalite(s1.Substring(1), s2.Substring(1));
        return (s1[0], s2[0]);

    }
}