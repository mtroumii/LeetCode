namespace LeetCode.P0778;

public class Solution
{
   public  static int   SwimInWater(int[][] grid)

    {
        
        (int, int) CurrentPosition = (0, 0), PotentielMove;
        int gridLength = grid.Length;
        HashSet<(int, int)> _AlreadySeen = new HashSet<(int, int)>
    {
       (0,0)
    };
        int _MaxTimeReached = 0;

        List<(int, int)> _EpsilonIndexes = new List<(int, int)>
     {
        (0,1),
        (1,0),
        (-1,0),
        (0,-1)

     };

        Dictionary<(int, int), int> mapIndexValue = new Dictionary<(int, int), int>();
        while (CurrentPosition != (gridLength - 1, gridLength - 1))
        {

            foreach (var eps in _EpsilonIndexes)
            {
                PotentielMove.Item1 = CurrentPosition.Item1 + eps.Item1;
                PotentielMove.Item2 = CurrentPosition.Item2 + eps.Item2;

                if (PotentielMove.Item1 >= 0 && PotentielMove.Item1 < gridLength && PotentielMove.Item2 >= 0 && PotentielMove.Item2 < gridLength && !_AlreadySeen.Contains(PotentielMove))
                {

                    mapIndexValue.Add(PotentielMove, grid[PotentielMove.Item1][PotentielMove.Item2]);
                }




            }
            int min = mapIndexValue
               .Min(e => e.Value);
            CurrentPosition = mapIndexValue
                .First(p => p.Value == min).Key;
            _MaxTimeReached = grid[CurrentPosition.Item1][CurrentPosition.Item2] > _MaxTimeReached ? grid[CurrentPosition.Item1][CurrentPosition.Item2] : _MaxTimeReached;
            _AlreadySeen.Add(CurrentPosition);

            mapIndexValue.Clear();




        }
        return _MaxTimeReached;


    }
}
