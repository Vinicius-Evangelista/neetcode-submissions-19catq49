public class Solution {
    public int SubarraySum(int[] nums, int k) {
        var seen = new Dictionary<int, int> { [0] = 1 };  // soma 0 antes de começar
        int prefix = 0, count = 0;

        foreach (var x in nums) {
            prefix += x;
            if (seen.TryGetValue(prefix - k, out var c))
                count += c;                                     // 1º: consulta
            seen[prefix] = seen.GetValueOrDefault(prefix) + 1;  // 2º: registra
        }
        return count;
    }
}