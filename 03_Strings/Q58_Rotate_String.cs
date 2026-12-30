using System;

// Read two strings; check whether the second is a rotation of the first.
class Solution
{
    static void Main(string[] args)
    {
        string s = Console.ReadLine() ?? "";
        string goal = Console.ReadLine() ?? "";

        // Every rotation appears inside s + s.
        bool answer = s.Length == goal.Length && (s + s).Contains(goal);

        Console.WriteLine(answer ? "true" : "false");
    }
}

// Time: O(n^2) worst case for substring search; space: O(n).
