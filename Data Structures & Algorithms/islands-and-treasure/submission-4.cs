public class Solution {
    public void islandsAndTreasure(int[][] grid) {
        int ROWS = grid.Length;
        int COLS = grid[0].Length;

        var visit = new HashSet<(int, int)>();
        var q = new Queue<(int r, int c)>();

        // Add all treasures as BFS sources
        for (int r = 0; r < ROWS; r++) {
            for (int c = 0; c < COLS; c++) {
                if (grid[r][c] == 0) {
                    q.Enqueue((r, c));
                    visit.Add((r, c));
                }
            }
        }

        // BFS helper
        void AddRoom(int r, int c) {
            if (r < 0 || c < 0 || r == ROWS || c == COLS
                || visit.Contains((r, c))
                || grid[r][c] == -1)
                return;

            visit.Add((r, c));
            q.Enqueue((r, c));
        }

        // BFS
        int dist = 0;
        while (q.Count > 0) {
            int levelSize = q.Count;          // snapshot current layer
            for (int i = 0; i < levelSize; i++) {
                var (r, c) = q.Dequeue();
                grid[r][c] = dist;

                AddRoom(r + 1, c);
                AddRoom(r - 1, c);
                AddRoom(r, c + 1);
                AddRoom(r, c - 1);
            }
            dist++;
        }        
    }
}
