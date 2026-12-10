public class Solution {
    public int SubarraySum(int[] nums, int k) {
        var prefixSums = new Dictionary<int, int>();

        int counter = 0;
        int sum = 0;
 
        prefixSums[0] = 1;

        foreach (var n in nums) {
            sum += n;

            int diff = sum - k;

            if (prefixSums.ContainsKey(diff)) {
                counter += prefixSums[diff];
            }

            if (!prefixSums.ContainsKey(sum)) {
                prefixSums[sum] = 0;
            }

            prefixSums[sum]++;
        }

        return counter;
    }
}