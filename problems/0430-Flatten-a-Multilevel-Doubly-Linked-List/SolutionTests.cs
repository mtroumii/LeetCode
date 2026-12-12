using LeetCode.problems._0430_Flatten_a_Multilevel_Doubly_Linked_List;
using Microsoft.VisualStudio.TestPlatform.Utilities;

namespace LeetCode.P0430;

public class SolutionTests
{

    private static void Link(Node a, Node b) { a.next = b; b.prev = a; }

    // valeurs en suivant next
    private static List<int> Forward(Node head)
    {
        var res = new List<int>();
        for (Node c = head; c != null; c = c.next) res.Add(c.val);
        return res;
    }

    // valeurs en suivant prev, depuis la fin
    private static List<int> Backward(Node head)
    {
        Node tail = head;
        while (tail?.next != null) tail = tail.next;

        var res = new List<int>();
        for (Node c = tail; c != null; c = c.prev) res.Add(c.val);
        return res;
    }

    private static bool NoChild(Node head)
    {
        for (Node c = head; c != null; c = c.next)
            if (c.child != null) return false;
        return true;
    }
   
    [Fact]
    public void Example1()
    {
        Node n1 = new Node(1), n2 = new Node(2), n3 = new Node(3), n4 = new Node(4),
           n5 = new Node(5), n6 = new Node(6), n7 = new Node(7), n8 = new Node(8),
           n9 = new Node(9), n10 = new Node(10), n11 = new Node(11), n12 = new Node(12);

        Link(n1, n2); Link(n2, n3); Link(n3, n4); Link(n4, n5); Link(n5, n6);

        Link(n7, n8); Link(n8, n9); Link(n9, n10);

       
        Link(n11, n12);

        n3.child = n7;     
        n8.child = n11;    

        
        Node inputHead = n1;


        Node OutputNode = Solution.Flatten(inputHead);


        Node m1 = new Node(1), m2 = new Node(2), m3 = new Node(3), m4 = new Node(4),
         m5 = new Node(5), m6 = new Node(6), m7 = new Node(7), m8 = new Node(8),
         m9 = new Node(9), m10 = new Node(10), m11 = new Node(11), m12 = new Node(12);



        Link(m1, m2);
        Link(m2, m3);
        Link(m3, m7);
        Link(m7, m8);
        Link(m8, m11);
        Link(m11, m12);
        Link(m12, m9);
        Link(m9, m10);
        Link(m10, m4);
        Link(m4, m5);
        Link(m5, m6);

        Node shouldBe = m1;
        var expected = new List<int> { 1, 2, 3, 7, 8, 11, 12, 9, 10, 4, 5, 6 };
        Assert.Equal(expected, Forward(OutputNode));                       // ordre via next
        Assert.Equal(Enumerable.Reverse(expected).ToList(), Backward(OutputNode));  // prev corrects
        Assert.True(NoChild(OutputNode));                                  // plus aucun child
        Assert.Null(OutputNode.prev);
    }
}
