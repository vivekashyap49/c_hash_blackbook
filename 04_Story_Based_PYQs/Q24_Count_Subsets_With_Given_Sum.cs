using System;

// Input: T; for each case n, n positive integers, and target sum.
class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int index = 0;
        int t = int.Parse(input[index++]);
        const long MOD = 1000000007;

        if (t < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        for (int test = 0; test < t; test++)
        {
            int n = int.Parse(input[index++]);
            if (n < 0 || n > 1000)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            int[] a = new int[n];

            for (int i = 0; i < n; i++)
            {
                a[i] = int.Parse(input[index++]);
                if (a[i] < 1 || a[i] > 1000)
                {
                    Console.WriteLine("INVALID INPUT");
                    return;
                }
            }

            int target = int.Parse(input[index++]);
            if (target < 1 || target > 1000)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            long[] dp = new long[target + 1];
            dp[0] = 1;

            foreach (int value in a)
            {
                // Backward traversal prevents reusing the same item.
                for (int sum = target; sum >= value; sum--)
                    dp[sum] = (dp[sum] + dp[sum - value]) % MOD;
            }

            Console.WriteLine(dp[target]);
        }
    }
}

// Time: O(T*n*target); DP space: O(target).
