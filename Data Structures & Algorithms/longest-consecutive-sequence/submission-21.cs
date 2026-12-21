public class Solution {
    public int LongestConsecutive(int[] nums) {
        var numSet = new HashSet<int>(nums);
        int maxLen = 0;

        foreach (int n in numSet) {
            // Only start counting a sequence if n is the beginning of one
            if (!numSet.Contains(n - 1)) {
                int cur = n;
                int curLen = 1;

                while (numSet.Contains(cur + 1)) {
                    cur++;
                    curLen++;
                }

                maxLen = Math.Max(maxLen, curLen);
            }
        }

        return maxLen;
        
    }
}
