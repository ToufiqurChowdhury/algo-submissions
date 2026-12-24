/**
 * Definition of Interval:
 * public class Interval {
 *     public int start, end;
 *     public Interval(int start, int end) {
 *         this.start = start;
 *         this.end = end;
 *     }
 * }
 */

public class Solution {
    public int MinMeetingRooms(List<Interval> intervals) {
        if (intervals.Count < 1)
            return 0;
        
        var sorted = intervals.OrderBy(x => x.start).ToList();

        var rooms = new PriorityQueue<int, int>();
        rooms.Enqueue(sorted[0].end, sorted[0].end);

        for (int i = 1; i < sorted.Count; i++) {
            int start = sorted[i].start, end = sorted[i].end;

            if (start >= rooms.Peek())
                rooms.Dequeue(); // free the room
            
            rooms.Enqueue(end, end); // assign new end time
        }

        return rooms.Count;

    }
}
