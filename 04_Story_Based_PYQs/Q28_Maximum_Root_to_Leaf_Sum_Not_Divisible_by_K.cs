// Q28 - Maximum Root-to-Leaf Path Sum Not Divisible by K
// Input:
// N
// N positive node values (nodes are numbered 1 to N)
// N-1 edges, each containing two node numbers u and v
// K (positive divisor)
// Output: Maximum root-to-leaf path sum that is NOT divisible by K.
// If no such path exists, print -1.
//
// The tree is rooted at node 1.
// An iterative DFS is used to avoid recursion-depth problems for N up to 100,000.

using System;
using System.Collections.Generic;

class Program
{
    static string[] tokens = new string[0];
    static int tokenIndex = 0;

    static string ReadToken()
    {
        while (tokenIndex >= tokens.Length)
        {
            string line = Console.ReadLine();
            if (line == null)
                return "";

            tokens = line.Split(new char[] { ' ', '\t' },
                StringSplitOptions.RemoveEmptyEntries);
            tokenIndex = 0;
        }

        return tokens[tokenIndex++];
    }

    static void Main()
    {
        int n;

        if (!int.TryParse(ReadToken(), out n) || n <= 0 || n > 100000)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        long[] values = new long[n + 1];

        for (int i = 1; i <= n; i++)
        {
            if (!long.TryParse(ReadToken(), out values[i]) || values[i] <= 0)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }
        }

        List<int>[] graph = new List<int>[n + 1];

        for (int i = 1; i <= n; i++)
            graph[i] = new List<int>();

        for (int i = 0; i < n - 1; i++)
        {
            int u, v;

            if (!int.TryParse(ReadToken(), out u) ||
                !int.TryParse(ReadToken(), out v) ||
                u < 1 || u > n || v < 1 || v > n || u == v)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            graph[u].Add(v);
            graph[v].Add(u);
        }

        long k;

        if (!long.TryParse(ReadToken(), out k) || k <= 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        // Each stack item stores: current node, parent node, path sum.
        Stack<Tuple<int, int, long>> stack =
            new Stack<Tuple<int, int, long>>();

        bool[] visited = new bool[n + 1];

        stack.Push(Tuple.Create(1, 0, values[1]));
        visited[1] = true;

        int visitedCount = 0;
        long maximumValidSum = -1;

        while (stack.Count > 0)
        {
            Tuple<int, int, long> state = stack.Pop();

            int node = state.Item1;
            int parent = state.Item2;
            long pathSum = state.Item3;

            visitedCount++;

            int childrenFound = 0;

            for (int i = 0; i < graph[node].Count; i++)
            {
                int nextNode = graph[node][i];

                if (nextNode == parent || visited[nextNode])
                    continue;

                visited[nextNode] = true;
                childrenFound++;

                long newPathSum = pathSum + values[nextNode];

                stack.Push(Tuple.Create(node: nextNode,
                    item2: node, item3: newPathSum));
            }

            // A node with no unvisited child is a leaf in this traversal.
            if (childrenFound == 0 && pathSum % k != 0)
            {
                if (pathSum > maximumValidSum)
                    maximumValidSum = pathSum;
            }
        }

        if (visitedCount != n)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        Console.WriteLine(maximumValidSum);

        // Time Complexity: O(N) for a tree with N nodes and N-1 edges.
        // Extra Space: O(N) for the adjacency lists, visited array and DFS stack.
    }
}
