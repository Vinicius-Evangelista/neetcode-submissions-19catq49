public class Solution {
 public int CountComponents(int n, int[][] edges) {
        List<List<int>> adj = new();
        for (int i = 0; i < n; i++) {
            adj.Add(new());
        }

        foreach (var e in edges) {
            adj[e[0]].Add(e[1]);
            adj[e[1]].Add(e[0]);
        }

        HashSet<int> visited = new();
        var count = 0;
        for (int j = 0; j < n; j++)
        {
            if (visited.Contains(j)) continue;
            Dfs(j, adj, visited);
            count++;
        }
        
        return count;
    }

    private void Dfs(int node, List<List<int>> edges, HashSet<int> visited) {
        if (visited.Contains(node))
            return;

        if (edges[node].Count == 0)
            return;

        visited.Add(node);

        foreach (var nei in edges[node])
        {
            if (!visited.Contains(nei))
            {
                Dfs(nei, edges, visited);
            }
        }
    }
}