namespace LeetCode.P0071;

public class Solution
{
    public static string SimplifyPath(string path)
    {
        string[] Directory = path.Split(new string[] { "///", "//", "/" },
                          StringSplitOptions.RemoveEmptyEntries);
        List<string> lstDirectory = new List<string>(Directory);
        Stack<string> qDirectory = new Stack<string>();
        foreach (string dir in Directory)
        {
            qDirectory.Push(dir);
        }
        string CanonicalPath = "";
        bool IrencontredAnIndices = false;
        while (qDirectory.Count > 0)
        {

            string Head = qDirectory.Pop();
            if (IrencontredAnIndices)
            {
                IrencontredAnIndices = false;
                continue;
            }
            if (Head == ".") continue;
            if (Head == "..")
            {
                IrencontredAnIndices = true;
                continue;
            }
            CanonicalPath += "/";
            CanonicalPath += Head;

        }
        CanonicalPath += "/";

        //Let's Reverse The Path By using a stack ; 
        Directory = CanonicalPath.Split(new string[] { "/" },
                          StringSplitOptions.RemoveEmptyEntries);
        foreach (string dir in Directory)
        {
            qDirectory.Push(dir);
        }
        CanonicalPath = "";
        while (qDirectory.Count > 0)
        {
            CanonicalPath += "/";
            CanonicalPath += qDirectory.Pop();
        }

        return CanonicalPath;


    }
}
