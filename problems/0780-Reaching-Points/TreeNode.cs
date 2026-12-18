using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.problems._0780_Reaching_Points
{
    public class TreeNode
    {
        public Point Point;
        public HashSet<TreeNode> Nodes = new HashSet<TreeNode>();

        public TreeNode(Point p)
        {
            Point = p;
        }

        public void LoadPoint()
        {
            if (Nodes.Count > 0) return; // déjà chargé

            foreach (Point p in Point.PointReachables())
            {
                Nodes.Add(new TreeNode(p));
            }
        }
    }

}
