public class Solution {
    public bool IsAnagram(string s, string t) {

        if (s.Length != t.Length)
            return false;

        var map = new int[26];

        for(int i = 0; i < s.Length; i++)
        {
            map[s[i] - 'a']++;
            map[t[i] - 'a']--;
        }

        return map.All(x => x == 0);
    }
}
