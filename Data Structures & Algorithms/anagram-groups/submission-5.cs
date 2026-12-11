public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {

        var dict = new Dictionary<string, List<string>>();

        foreach (var s in strs) {
            
            int[] hash = new int[26];
            
            for (int i = 0; i < s.Length; i++) {
                hash[s[i] - 'a']++;
            }

            string key = string.Join(',', hash);

            if(!dict.ContainsKey(key))
                dict[key] = new List<string>();

            dict[key].Add(s);
        }

        return dict.Values.ToList();
    }
}
