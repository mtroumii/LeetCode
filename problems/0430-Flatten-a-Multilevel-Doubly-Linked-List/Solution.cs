using LeetCode.problems._0430_Flatten_a_Multilevel_Doubly_Linked_List;
using System.Xml.Linq;
 
namespace LeetCode.P0430;

public class Solution
{
   public  static Node Flatten(Node head)
    {
        if (head == null) return null;

        var stkNodes = new Stack<Node>();
        Node curr = head;

        while (!(curr.next == null && curr.child == null && stkNodes.Count <= 0))
        {
            if (curr.child != null)
            {
                if (curr.next != null) stkNodes.Push(curr.next);

                curr.next = curr.child;
                curr.next.prev = curr;
                curr.child = null;
                curr = curr.next;
            }
            else if (curr.next == null)
            {
                Node next = stkNodes.Pop();
                curr.next = next;
                next.prev = curr;
                curr = next;
            }
            else
            {
                curr = curr.next;
            }
        }
        return head;
    }
}
