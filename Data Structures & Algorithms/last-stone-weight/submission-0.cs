public class Solution {
    public int LastStoneWeight(int[] stones) {
        
        var pq = new PriorityQueue<int, int>(stones.Select(x => (x, -x)));

        while (pq.Count >= 2)
        {
            var firstStone = pq.Dequeue();
            var secondStone = pq.Dequeue();

            if (secondStone < firstStone)
            {
                var newStoneWeight = firstStone - secondStone;
                pq.Enqueue(newStoneWeight, -newStoneWeight);
            }
        }

        return pq.Count == 1 ? pq.Dequeue() : 0;
    }
}
