namespace MinOpsToMakeAUniGrid
{
    internal class UniGridSolution
    {

        public int MinOperations(int[][] grid, int x)
        {
            SortedDictionary<int, int> freq = new SortedDictionary<int, int>();

            for (int i = 0; i < grid.Length; i++)
                for (int j = 0; j < grid[i].Length; j++)
                    freq[grid[i][j]] = freq.GetValueOrDefault(grid[i][j], 0) + 1;

            int n = grid.Length * grid[0].Length;

            
            int cumulative = 0;
            int median = 0;
            foreach (var kv in freq)
            {
                cumulative += kv.Value;
                if (cumulative * 2 >= n)  
                {
                    median = kv.Key;
                    break;
                }
            }

            
            int minDiff = 0;
            foreach (var kv in freq)
                if (Math.Abs(kv.Key - median) % x != 0)
                    return -1;
                else
                    minDiff += Math.Abs(kv.Key - median) / x * kv.Value;

            return minDiff;
        }
        public int MinOperationsV2(int[][] grid, int x)
        {
            int n = grid[0].Length * grid.Length;
            int cols = grid[0].Length;

            if (n == 1) return 0;

            Dictionary<int, int> diffs = new Dictionary<int, int>();

            for (int k = 0; k < n; k++)
                diffs[k] = 0;

            for (int i = 0; i < n; i++)
            {
                int current = grid[i / cols][i % cols];

                for (int j = i; j < n; j++)
                {
                    int other = grid[j / cols][j % cols];
                    int diff = Math.Abs(other - current);

                    if (diff % x != 0)
                        return -1;

                    int ops = diff / x;
                    diffs[i] += ops;
                    diffs[j] += ops;
                }
            }

            return diffs.Values.Min();
        }
    }
}
