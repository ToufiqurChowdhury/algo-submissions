public class Solution {
    public int[][] Insert(int[][] intervals, int[] newInterval) {
        var res = new List<int[]>();
        var n = intervals.Count();

        for (int i=0; i < n; i++){
            // new interval end time is before current interval start time
            if (newInterval[1] < intervals[i][0]){
                res.Add(newInterval);
                for(int j=i; j<n ; j++){
                    res.Add(intervals[j]);
                }
                return res.ToArray();
            }
            // new interval start time is after current interval end time
            else if (newInterval[0] > intervals[i][1]) {
                res.Add(intervals[i]);
            }
            else {
                newInterval = new int[]{
                    Math.Min(newInterval[0], intervals[i][0]),
                    Math.Max(newInterval[1], intervals[i][1])
                };
            }
        }

        res.Add(newInterval);
        return res.ToArray();
    }
}
