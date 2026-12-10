public class Solution {
    public int CanCompleteCircuit(int[] gas, int[] cost) {
        
        var maxGas = gas.Sum();
        var maxCost = cost.Sum();
        if(maxCost > maxGas) return -1;

        int idx = 0;
        int total = 0;
        
        for(int i = 0; i < cost.Length; i++)
        {
            total += gas[i] - cost[i];
            
            if (total < 0)
                {
                    total = 0;
                    idx = i + 1; 
                }
        }

        return idx;
    }
}
