using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.problems._0715_Range_Module
{
    public class ListNode
    {

       public   (int, int) node;
       public   ListNode Next;
        public ListNode() { }
       public  ListNode((int, int) tuple)
        {
            this.node = tuple;
        }
    }
}
