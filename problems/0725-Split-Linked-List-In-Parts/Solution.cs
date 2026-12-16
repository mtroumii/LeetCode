using LeetCode.problems._0715_Range_Module;
using LeetCode.problems._0725_Split_Linked_List_In_Parts;

namespace LeetCode.P0725;

public class Solution
{
  public static   List<ListNode> SplitListToParts(problems._0725_Split_Linked_List_In_Parts.ListNode head, int k)
    {
        List<ListNode> nodes = new List<ListNode>();
        int Length = head.Length();
        int p_q = Length / k;
        int p_r = Length % k;

        problems._0725_Split_Linked_List_In_Parts.ListNode newHead = head;
        for (int i = 0; i < k; i++)
        {
            // les p_r premières parties ont un élément de plus
            int size = p_q + (i < p_r ? 1 : 0);

            if (size == 0)
            {
                nodes.Add(ListNode.getNullNode());
                continue;
            }

            problems._0725_Split_Linked_List_In_Parts.ListNode oldHead = newHead;
            problems._0725_Split_Linked_List_In_Parts.ListNode curr = oldHead;
            for (int index = 1; index < size; index++)   // size - 1 pas
            {
                curr = curr.next;
            }

            newHead = curr.next;
            curr.next = null;      // on coupe la liste
            nodes.Add(oldHead);
        }
        return nodes;
    }
}
