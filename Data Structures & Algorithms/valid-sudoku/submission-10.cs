public class Solution {
    public bool IsValidSudoku(char[][] board) {
        var rows = new HashSet<char>[9];
        var cols = new HashSet<char>[9];
        var squares = new HashSet<char>[3, 3];

        for (int i = 0; i < 9; i++) {
            rows[i] = new HashSet<char>();
            cols[i] = new HashSet<char>();
            for (int j = 0; j < 3; j++)
                for (int k = 0; k < 3; k++)
                    if (squares[j, k] == null)
                        squares[j, k] = new HashSet<char>();
        }

        for (int r = 0; r < 9; r++) {
            for (int c = 0; c < 9; c++) {
                char v = board[r][c];
                if (v == '.') continue;

                var box = squares[r / 3, c / 3];
                if (rows[r].Contains(v) || cols[c].Contains(v) || box.Contains(v))
                    return false;

                rows[r].Add(v);
                cols[c].Add(v);
                box.Add(v);
            }
        }

        return true;
    }
}
