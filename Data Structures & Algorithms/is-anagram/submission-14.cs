public class Solution {
    public bool IsAnagram(string s, string t) {

        if (s.Length != t.Length){
            return false;
        }

        var charmap = new int[26];

        foreach(char c in s) {
            int idx = c - 'a';
            charmap[idx] += 1;
        }

        foreach(char c in t){
            int idx = c - 'a';
            charmap[idx] -= 1;

            if(charmap[idx] < 0){
                return false;
            }
        }

        return true;
    }
}
