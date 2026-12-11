public class Solution {
    public int[] TwoSum(int[] numbers, int target) {
        
        int l = 0, r = numbers.Length - 1;
        int[] res = new int[2];

        while(l < r)
        {
            var result = numbers[l] + numbers[r];

            if(result > target)
                r--;

            if(result < target)
                l++;

            if (result == target)
                return [l + 1, r + 1];
            
        }

        return res;
    }
}
