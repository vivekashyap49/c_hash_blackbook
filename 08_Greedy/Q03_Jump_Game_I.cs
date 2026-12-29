// Q03 - Jump Game I
// Blackbook question.
//
// You are given an array where each value represents the maximum
// number of steps you can jump forward from that position.
// Return true if you can reach the last index.
//
// Input:
// n
// a1 a2 ... an
//
// Output: true or false
//
// Example 1:
// Input:
// 5
// 2 3 1 1 4
// Output:
// true
//
// Example 2:
// Input:
// 5
// 3 2 1 0 4
// Output:
// false

using System;

class Program
{
    static void Main()
    {
        string[] input = Console.In.ReadToEnd().Split(
            new char[] { ' ', '\n', '\r', '\t' },
            StringSplitOptions.RemoveEmptyEntries);

        int index = 0;
        int n;

        if (input.Length == 0 ||
            !int.TryParse(input[index++], out n) ||
            n < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        if (input.Length - index < n)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int[] jumps = new int[n];

        for (int i = 0; i < n; i++)
        {
            if (!int.TryParse(input[index++], out jumps[i]) || jumps[i] < 0)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }
        }

        // An empty array has no last index to reach.
        if (n == 0)
        {
            Console.WriteLine("false");
            return;
        }

        // maxReach stores the farthest index we can reach so far.
        long maxReach = 0;
        bool canReachLastIndex = true;

        for (int i = 0; i < n; i++)
        {
            // If current index is beyond maxReach, it cannot be visited.
            if (i > maxReach)
            {
                canReachLastIndex = false;
                break;
            }

            long reachFromCurrentIndex = (long)i + jumps[i];

            if (reachFromCurrentIndex > maxReach)
                maxReach = reachFromCurrentIndex;

            // We have already found a way to reach the last index.
            if (maxReach >= n - 1)
                break;
        }

        Console.WriteLine(canReachLastIndex ? "true" : "false");

        // Time Complexity: O(n), one pass through the array.
        // Extra Space: O(n) for the input array; O(1) auxiliary space.
    }
}
