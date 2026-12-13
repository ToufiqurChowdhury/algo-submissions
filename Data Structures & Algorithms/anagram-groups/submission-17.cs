public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {

        var map = new Dictionary<string, List<string>>();

        foreach (string s in strs){
            var charmap = new int[26];
            foreach(char c in s){
                int idx = c-'a';
                charmap[idx] += 1;
            }
            var key = string.Join(",", charmap);
            if(!map.ContainsKey(key)){
                map[key] = new List<string>();
            }
            map[key].Add(s);
        }

        return map.Values.ToList();
        
    }
}
