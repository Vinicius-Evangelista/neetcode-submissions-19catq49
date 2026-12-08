public class Solution {
    public bool IsAnagram(string s, string t) {

        if (s.Length != t.Length)
            return false;

        var sanitazedS = new string(s.ToLower().Trim().Where(x => char.IsLetter(x)).ToArray());
        var sanitazedT = new string(t.ToLower().Trim().Where(x => char.IsLetter(x)).ToArray());

        int[] counter = new int[26];

        for(int i = 0; i < s.Length; i++)
        {
            counter[sanitazedS[i] - 'a']++;
            counter[sanitazedT[i] - 'a']--;
        }
            
        return counter.All(x => x == 0);
    }
}
