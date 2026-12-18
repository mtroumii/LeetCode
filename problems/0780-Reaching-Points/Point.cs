using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode.problems._0780_Reaching_Points
{
    public class Point
    {
        public int X;
        public int Y;

        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }

        public bool CanReach(Point p)
        {
            return (p.X == X && p.Y == X + Y) ||
                   (p.X == X + Y && p.Y == Y);
        }

        // Distance euclidienne arrondie (au seuil supérieur)
        public int GetDistanceTo(Point p)
        {
            double dx = p.X - X;
            double dy = p.Y - Y;
            return (int)Math.Ceiling(Math.Sqrt(dx * dx + dy * dy));
        }

        public HashSet<Point> PointReachables()
        {
            HashSet<Point> reachablePoints = new HashSet<Point>();

            Point p1 = new Point(X, X + Y);
            Point p2 = new Point(X + Y, Y);

            reachablePoints.Add(p1);
            reachablePoints.Add(p2);

            return reachablePoints;
        }

        // Nécessaire pour comparer deux points par leurs valeurs
        public override bool Equals(object obj)
        {
            return obj is Point o && o.X == X && o.Y == Y;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y);
        }
    }
}
