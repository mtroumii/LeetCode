using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.problems._0725_Split_Linked_List_In_Parts
{
    public class ListNode
    {
        public int val;
        public ListNode next;

        public ListNode(int val)
        {
            this.val = val;
        }

        public int Length()
        {
            int count = 0;
            for (ListNode n = this; n != null; n = n.next) count++;
            return count;
        }

        public void Print()
        {
            for (ListNode n = this; n != null; n = n.next)
                Console.Write(n.val + " ");
            Console.WriteLine();
        }

        public static ListNode getNullNode() => null;
    }
}
