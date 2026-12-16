namespace LeetCode.P0726;

public class Solution
{

  
  
public static  string CountOfAtoms(string formula)
    {
        var dMapping = new Dictionary<string, int>();
        var Buffers = new Stack<Dictionary<string, int>>(); 
        int i = 0;

        while (i < formula.Length)
        {
            char c = formula[i];

            if (c == '(')
            {
                Buffers.Push(dMapping);                   
                dMapping = new Dictionary<string, int>();
                i++;
            }
            else if (c == ')')
            {
                i++;
                int digit = LireNombre(formula, ref i);
                var parent = Buffers.Pop();

                foreach (var entry in dMapping)             
                    parent[entry.Key] = parent.GetValueOrDefault(entry.Key) + entry.Value * digit;

                dMapping = parent;
            }
            else 
            {
                string Buffer = c.ToString();
                i++;
                while (i < formula.Length && char.IsLower(formula[i]))
                    Buffer += formula[i++];

                int digit = LireNombre(formula, ref i);
                dMapping[Buffer] = dMapping.GetValueOrDefault(Buffer) + digit;
            }
        }

        string res = "";
        foreach (var entry in dMapping.OrderBy(r => r.Key, StringComparer.Ordinal))
        {
            res += entry.Key;
            res += entry.Value == 1 ? "" : entry.Value.ToString();
        }
        return res;
    }

   private static  int LireNombre(string s, ref int i)
    {
        int n = 0;
        while (i < s.Length && char.IsDigit(s[i]))
            n = n * 10 + (s[i++] - '0');
        return n == 0 ? 1 : n;    
    }
}
