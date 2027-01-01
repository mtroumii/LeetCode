using Microsoft.VisualStudio.TestPlatform.ObjectModel.Client.Payloads;

namespace LeetCode.P0803;

public class Solution
{
   public static  int[] HitBricks(int[][] grid, int[][] hits)
    {
        int[] res = new int[hits.Length];
        int currentCount = GetConnectedBricksCount(grid);
        int i = 0;

        foreach (var hit in hits)
        {
            if (grid[hit[0]][hit[1]] == 0)
            {
                res[i] = 0;
            }
            else
            {
                grid[hit[0]][hit[1]] = 0;   // on enlève la brique avant de recompter
                int newCount = GetConnectedBricksCount(grid);

                // -1 : la brique frappée ne compte pas comme brique tombée
                res[i] = Math.Max(0, currentCount - newCount - 1);
                currentCount = newCount;
            }
            i++;
        }
        return res;
    }

     private static  int GetConnectedBricksCount(int[][] grid)
    {
        int count = 0;
        for (int r = 0; r < grid.Length; r++)
            for (int c = 0; c < grid[0].Length; c++)
                if (IsStableBrick(grid, (r, c), new HashSet<(int, int)>()))
                    count++;
        return count;
    }

   private static  bool IsStableBrick(int[][] grid, (int r, int c) brick, HashSet<(int, int)> visited)
    {
        var (r, c) = brick;

        if (r < 0 || r >= grid.Length || c < 0 || c >= grid[0].Length) return false;
        if (grid[r][c] == 0) return false;
        if (!visited.Add(brick)) return false;   // déjà visitée : évite la boucle infinie
        if (r == 0) return true;                 // touche le plafond

        return IsStableBrick(grid, (r - 1, c), visited)   // haut
            || IsStableBrick(grid, (r + 1, c), visited)   // bas
            || IsStableBrick(grid, (r, c - 1), visited)   // gauche
            || IsStableBrick(grid, (r, c + 1), visited);  // droite
    }
}
