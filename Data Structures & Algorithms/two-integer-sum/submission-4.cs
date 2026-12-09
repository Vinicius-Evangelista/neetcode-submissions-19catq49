public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        if (nums.Length == 0)
            return [];

        var dict = new Dictionary<int, int>();

        for(int i = 0; i < nums.Length; i++)
        {
            var result = target - nums[i];

            if(dict.TryGetValue(nums[i], out int idx))
                return [Math.Min(idx, i), i];
            
            dict[result] = i;
        }

        return [-1, -1];
    }
}
