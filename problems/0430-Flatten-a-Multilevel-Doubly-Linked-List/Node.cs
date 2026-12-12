using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.problems._0430_Flatten_a_Multilevel_Doubly_Linked_List
{
    public class Node
    {            
            public int val;
            public Node prev;
            public Node next;
            public Node child;
            public Node(int val) { this.val = val; }
        }


}
