public class Solution {

    private Dictionary<int, List<int>> map = new Dictionary<int, List<int>>();  
    private HashSet<int> cyCheck = new HashSet<int>();      

    public bool CanFinish(int numCourses, int[][] prerequisites) {


        for (int i = 0; i < numCourses; i++) {
            map[i] = new List<int>();
        }
        foreach(var preq in prerequisites)
        {
            map[preq[0]].Add(preq[1]);
        }

        for(int c = 0; c < numCourses; c++)
        {
            if(!Dfs(c))
                return false;
        }

        return true;
    }

    private bool Dfs(int crs)
    {
        if(cyCheck.Contains(crs))
            return false;

        if (map[crs].Count == 0)
            return true;

        cyCheck.Add(crs);
        
        foreach(int c in map[crs])
        {
            if(!Dfs(c))
                return false;
        }

        cyCheck.Remove(crs);
        map[crs].Clear();
        return true;
    }
}
