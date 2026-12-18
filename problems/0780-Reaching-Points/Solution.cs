using LeetCode.problems._0780_Reaching_Points;

namespace LeetCode.P0780;

public class Solution
{
    private  static  bool CanReach(Point p, TreeNode node, int depth = 15)
    {
        if (node.Point.Equals(p)) return true;
        if (depth == 0) return false;

        node.LoadPoint();

        foreach (TreeNode child in node.Nodes)
        {
            if (CanReach(p, child, depth - 1)) return true;
        }
        return false;
    }



  public  static  bool ReachingPoints(int sx, int sy, int tx, int ty)
    {
        Point s_p = new Point(sx, sy); 
        Point t_p  = new Point(tx, ty);
        int Depth = s_p.GetDistanceTo(t_p); 
        TreeNode treeNode = new TreeNode(s_p);
        return CanReach(s_p, treeNode, Depth); 
    }
}
