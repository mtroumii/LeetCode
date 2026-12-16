using LeetCode.problems._0715_Range_Module;

namespace LeetCode.P0715;


    public class RangeModule
    {


        private ListNode  head;

      
        public RangeModule()
        {

        }

        public void AddRange(int left, int right)
        {
            ListNode Curr = head, prev = null;

            // 1. Ta boucle, avec le test de null
            while (Curr != null && left > Curr.node.Item1)
            {
                prev = Curr;
                Curr = Curr.Next;
            }

            ListNode node;
            if (prev != null && left <= prev.node.Item2)
            {
                // 2. Le nouvel intervalle touche le précédent : on étend celui-ci
                node = prev;
                node.node = (prev.node.Item1, Math.Max(prev.node.Item2, right));
            }
            else
            {
                // 3. Sinon, on insère un nœud entre prev et Curr
                node = new ListNode((left, right));
                node.Next = Curr;

                if (prev == null) head = node;
                else prev.Next = node;
            }

            // 4. On absorbe tous les suivants qui chevauchent
            while (node.Next != null && node.Next.node.Item1 <= node.node.Item2)
            {
                node.node = (node.node.Item1, Math.Max(node.node.Item2, node.Next.node.Item2));
                node.Next = node.Next.Next;
            }
        }


    public bool QueryRange(int left, int right)
    {
        ListNode curr = head;
        while (curr != null)
        {
            if (curr.node.Item1 <= left && curr.node.Item2 >= right) return true;
            curr = curr.Next;
        }
        return false;
    }



    public void RemoveRange(int left, int right)
        {
            ListNode prev = null, startingNode = head;

            // 1. Premier intervalle qui se termine après left
            while (startingNode != null && startingNode.node.Item2 <= left)
            {
                prev = startingNode;
                startingNode = startingNode.Next;
            }
            if (startingNode == null) return; // rien à supprimer

            // 2. Premier intervalle qui se termine après right
            ListNode endingNode = startingNode;
            while (endingNode != null && endingNode.node.Item2 <= right)
            {
                endingNode = endingNode.Next;
            }

            // 3. startingNode dépasse à gauche : on garde [début, left]
            if (startingNode.node.Item1 < left)
            {
                // Cas spécial : [left, right] est à l'intérieur d'un seul intervalle
                if (startingNode == endingNode)
                {
                    ListNode reste = new ListNode((right, startingNode.node.Item2));
                    reste.Next = startingNode.Next;
                    startingNode.node = (startingNode.node.Item1, left);
                    startingNode.Next = reste;
                    return;
                }

                startingNode.node = (startingNode.node.Item1, left);
                prev = startingNode;
            }

            // 4. endingNode chevauche right : on garde [right, fin]
            if (endingNode != null && endingNode.node.Item1 < right)
            {
                endingNode.node = (right, endingNode.node.Item2);
            }

            // 5. On relie, ce qui supprime tous les nœuds entre les deux
            if (prev == null) head = endingNode;
            else prev.Next = endingNode;
        }
    }


