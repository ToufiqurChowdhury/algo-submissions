public class Solution {
    public int[][] Merge(int[][] intervals) {
        // Sort by start time
        Array.Sort(intervals, (a,b) => a[0].CompareTo(b[0]));

        var res = new List<int[]>();
        res.Add(intervals[0]);

        for (int i = 1; i < intervals.Length; i++) {
            int st = intervals[i][0];
            int et = intervals[i][1];
            int prev_et = res[res.Count - 1][1];

            if (st <= prev_et) {
                res[res.Count - 1][1] = Math.Max(prev_et, et);
            } else {
                res.Add(new int[] { st, et });
            }
        }

        return res.ToArray();
    }
}
