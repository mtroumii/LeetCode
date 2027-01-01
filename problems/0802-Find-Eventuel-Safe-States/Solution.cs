namespace LeetCode.P0802;

public class Solution
{

    public  static  IList<int> EventualSafeNodes(int[][] graph)
    {
        IList<int> safesNodes = new List<int>();
        SortedSet<int> ssSafeNode = new SortedSet<int>(); 


        for(int i =  0;i < graph.Length; i ++ )
        {
            int[] state = new int[graph.Length];
            if (IsSafeNode(graph, state, i)) ssSafeNode.Add(i);


        }
        return ssSafeNode.ToList().OrderBy(t => t).ToList();
         }










    private  static  bool IsSafeNode(int[][] graph, int[] state, int node)
    {
        if (state[node] != 0) return state[node] == 2;

        state[node] = 1;

        foreach (int next in graph[node])
        {
            if (!IsSafeNode(graph, state, next)) return false;
        }

        state[node] = 2;
        return true;
    }
}
