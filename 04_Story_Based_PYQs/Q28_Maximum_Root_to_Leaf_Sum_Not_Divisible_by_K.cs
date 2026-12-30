using System;
using System.Collections.Generic;

// Input: N, N positive node values, N-1 undirected edges, and K. Root is node 1.
class State
{
    public int Node;
    public long Sum;

    public State(int node, long sum)
    {
        Node = node;
        Sum = sum;
    }
}

class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int index = 0;
        int n = int.Parse(input[index++]);

        if (n <= 0 || n > 100000)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        long[] a = new long[n + 1];
        List<int>[] graph = new List<int>[n + 1];

        for (int i = 1; i <= n; i++)
        {
            a[i] = long.Parse(input[index++]);

            if (a[i] <= 0)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            graph[i] = new List<int>();
        }

        for (int i = 0; i < n - 1; i++)
        {
            int u = int.Parse(input[index++]);
            int v = int.Parse(input[index++]);

            if (u < 1 || u > n || v < 1 || v > n || u == v)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            graph[u].Add(v);
            graph[v].Add(u);
        }

        long k = long.Parse(input[index++]);
        if (k <= 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        // Iterative DFS avoids stack overflow on deep trees.
        Stack<State> stack = new Stack<State>();
        bool[] visited = new bool[n + 1];

        stack.Push(new State(1, a[1]));
        visited[1] = true;
        int visitedCount = 0;
        long max = -1;

        while (stack.Count > 0)
        {
            State current = stack.Pop();
            visitedCount++;
            bool leaf = true;

            foreach (int next in graph[current.Node])
            {
                if (visited[next])
                    continue;

                leaf = false;
                visited[next] = true;
                stack.Push(new State(next, current.Sum + a[next]));
            }

            if (leaf && current.Sum % k != 0)
                max = Math.Max(max, current.Sum);
        }

        if (visitedCount != n)
            Console.WriteLine("INVALID INPUT");
        else
            Console.WriteLine(max);
    }
}

// Time: O(n); space: O(n).
