using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.problems._0895_Maximum_Frequency_Stack
{
  
    public class FreqStack
    {

        Stack<int> stFreq = new Stack<int>();
        Dictionary<int, int> elemntFreqencyMapping = new Dictionary<int, int>();
        Stack<int> _forDeleting = new Stack<int>();
        bool ThereIsTwoMaximum = false;
        int Max = 0;

        public FreqStack()
        {
            // (1,2,2,3,3,4,6,5 ; 3) -> (1,2,2,3,4,6,5)
        }

        public void Push(int val)
        {
            stFreq.Push(val);
            if (elemntFreqencyMapping.ContainsKey(val))
            {
                elemntFreqencyMapping[val]++;
            }
            else
            {
                elemntFreqencyMapping.Add(val, 1);
            }
            Max = Max < elemntFreqencyMapping[val] ? elemntFreqencyMapping[val] : Max;
        }

        public int Pop()
        {
            HashSet<int> ToDelete = elemntFreqencyMapping
                .Where(g => g.Value == Max)
                .Select(g => g.Key)
                .ToHashSet();

            ThereIsTwoMaximum = ToDelete.Count > 1;

            int deleted = _deleteElement(ToDelete);

            elemntFreqencyMapping[deleted]--;
            if (elemntFreqencyMapping[deleted] == 0) elemntFreqencyMapping.Remove(deleted);

            // Si un seul élément avait la fréquence maximale, le maximum baisse de 1.
            if (!ThereIsTwoMaximum) Max--;

            return deleted;
        }

        private int _deleteElement(HashSet<int> set)
        {
            int DeletedItem = 0;
            //This function delete The Val
            while (!set.Contains(stFreq.Peek()))
            {
                _forDeleting.Push(stFreq.Pop());
            }
            DeletedItem = stFreq.Pop();
            while (_forDeleting.Count > 0) stFreq.Push(_forDeleting.Pop());

            return DeletedItem;
        }
    }
}
