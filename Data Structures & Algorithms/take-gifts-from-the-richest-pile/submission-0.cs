public class Solution {
    public long PickGifts(int[] gifts, int k) {
        var pq = new PriorityQueue<int, int>();

        foreach (var g in gifts) pq.Enqueue(g, -g);

        while (k-- > 0) {
            int result = Convert.ToInt32(Math.Floor(Math.Sqrt(pq.Dequeue())));
            pq.Enqueue(result, -result);
        }

        long sum = 0;

        while (pq.Count > 0)
            sum += pq.Dequeue();
        
        return sum;
    }
}