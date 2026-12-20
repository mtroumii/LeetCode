using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.problems._0893_Groups_of_Special_Equivalent_Strings
{
    public class StrPr
    {
        public string Str { get; set; }

        public StrPr() { Str = string.Empty; }
        public StrPr(string s) { Str = s; }

        public int Length => Str.Length;
        public char this[int i] => Str[i];

        public override string ToString() => Str;
        public override bool Equals(object obj) => obj is StrPr o && o.Str == Str;
        public override int GetHashCode() => Str.GetHashCode();

        // Hamming distance: number of positions where the two strings differ.
        // Only defined for strings of equal length.
        public int GetMinDistance(StrPr other)
        {
            if (other.Length != Length)
                throw new ArgumentException("Strings must have the same length.");

            int dis = 0;
            for (int i = 0; i < Length; i++)
                if (Str[i] != other.Str[i]) dis++;
            return dis;
        }

        // All strings reachable in ONE move.
        // A move = swap characters at positions i and j where j - i is even (2, 4, 6, ...).
        public HashSet<StrPr> GetAllPossibleNeighbours()
        {
            var result = new HashSet<StrPr>();
            for (int i = 0; i < Length; i++)
            {
                for (int j = i + 2; j < Length; j += 2)
                {
                    char[] work = Str.ToCharArray();      // strings are immutable in C#
                    (work[i], work[j]) = (work[j], work[i]);
                    result.Add(new StrPr(new string(work)));
                }
            }
            return result;
        }

        // Exact answer, no search needed.
        // Swapping positions with an even gap never moves a character between
        // even and odd positions, so the target is reachable iff the characters at
        // even indexes (and, separately, at odd indexes) are the same multiset.
        public bool CanBeReached(StrPr target)
        {
            if (target.Length != Length) return false;

            return SameMultiset(Str, target.Str, 0) && SameMultiset(Str, target.Str, 1);
        }

        private static bool SameMultiset(string a, string b, int start)
        {
            var counts = new Dictionary<char, int>();
            for (int i = start; i < a.Length; i += 2)
            {
                counts.TryGetValue(a[i], out int c);
                counts[a[i]] = c + 1;
            }
            for (int i = start; i < b.Length; i += 2)
            {
                if (!counts.TryGetValue(b[i], out int c) || c == 0) return false;
                counts[b[i]] = c - 1;
            }
            return true;
        }

        // Faithful version of the ORIGINAL idea (greedy hill-climbing on Hamming
        // distance). Kept for comparison; it is a heuristic and can get stuck, so
        // prefer CanBeReached.
        public bool CanBeReachedGreedy(StrPr target)
        {
            if (target.Length != Length) return false;

            var visited = new HashSet<StrPr>();
            var current = this;
            int maxSteps = GetMinDistance(target);

            for (int step = 0; step <= maxSteps; step++)
            {
                if (current.Equals(target)) return true;
                visited.Add(current);

                var candidates = current.GetAllPossibleNeighbours()
                                        .Where(s => !visited.Contains(s))
                                        .ToList();
                if (candidates.Count == 0) return false;

                int best = candidates.Min(s => s.GetMinDistance(target));
                current = candidates.First(s => s.GetMinDistance(target) == best);
            }
            return current.Equals(target);
        }
    }
}
