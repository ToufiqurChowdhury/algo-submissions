public class Solution {
    public int EraseOverlapIntervals(int[][] intervals) {
        Array.Sort(intervals, (a,b)=>a[0].CompareTo(b[0]));
        int res = 0;

        var prev_et = intervals[0][1];
        for (int i = 1; i<intervals.Length; i++) {
            var st = intervals[i][0];
            var et = intervals[i][1];

            if (st >= prev_et){
                prev_et = et;
            }else {
                res++;
                prev_et = Math.Min(prev_et, et);
            }
        }

        return res;
    }
}
