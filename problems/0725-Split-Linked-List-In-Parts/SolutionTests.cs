
using LeetCode.P0725;
using LeetCode.problems._0715_Range_Module;
using LeetCode.problems._0725_Split_Linked_List_In_Parts;
using Xunit;

public class SolutionTests
{
    [Fact]
    public void Example1()
    {
        // head = [1,2,3], k = 5
        ListNode head = new ListNode(1);
        head.next = new ListNode(2);
        head.next.next = new ListNode(3);

        var parts = Solution.SplitListToParts(head, 5);

        Assert.Equal(5, parts.Count);

        Assert.Equal(1, parts[0].val);
        Assert.Null(parts[0].next);

        Assert.Equal(2, parts[1].val);
        Assert.Null(parts[1].next);

        Assert.Equal(3, parts[2].val);
        Assert.Null(parts[2].next);

        Assert.Null(parts[3]);
        Assert.Null(parts[4]);
    }

    [Fact]
    public void Example2()
    {
        // head = [1,2,...,10], k = 3
        ListNode head = null;
        for (int v = 10; v >= 1; v--)
        {
            var node = new ListNode(v);
            node.next = head;
            head = node;
        }

        var parts = Solution.SplitListToParts(head, 3);

        Assert.Equal(3, parts.Count);
        AssertList(parts[0], 1, 2, 3, 4);
        AssertList(parts[1], 5, 6, 7);
        AssertList(parts[2], 8, 9, 10);
    }

    // Vérifie les valeurs puis la fin de la liste
    private static void AssertList( ListNode node, params int[] attendu)
    {
        foreach (int v in attendu)
        {
            Assert.NotNull(node);
            Assert.Equal(v, node.val);
            node = node.next;
        }
        Assert.Null(node);
    }
}