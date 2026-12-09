public class NumArray {

    private int[] _prefix { get; set; } 

    public NumArray(int[] nums) {
        var sum = 0;
        var prefix = new int[nums.Length];
        
        for(int i = 0; i < prefix.Length; i++)
            prefix[i] = sum += nums[i];

        _prefix = prefix;
    }
    
    public int SumRange(int left, int right) {
        
        int rightSum = _prefix[right];
        int leftSum = left > 0 ? _prefix[left - 1] : 0;
        return rightSum - leftSum; 
    }
}

/**
 * Your NumArray object will be instantiated and called as such:
 * NumArray obj = new NumArray(nums);
 * int param_1 = obj.SumRange(left,right);
 */