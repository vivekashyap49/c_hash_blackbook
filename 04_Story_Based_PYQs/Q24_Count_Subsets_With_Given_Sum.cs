// Q24 - Count Subsets With a Given Sum
// Input:
// T (number of test cases)
// For each test case:
// n
// n integers
// target sum
// Output: Number of subsets with the target sum, modulo 1,000,000,007.
//
// Every array position is a separate item. Equal values at different positions
// are treated as different choices.

using System;

class Program
{
    const long MOD = 1000000007;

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
        int testCases;

        if (!int.TryParse(ReadToken(), out testCases) || testCases < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        for (int test = 0; test < testCases; test++)
        {
            int n;

            if (!int.TryParse(ReadToken(), out n) || n < 0 || n > 1000)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            int[] numbers = new int[n];

            for (int i = 0; i < n; i++)
            {
                if (!int.TryParse(ReadToken(), out numbers[i]) ||
                    numbers[i] <= 0 || numbers[i] > 1000)
                {
                    Console.WriteLine("INVALID INPUT");
                    return;
                }
            }

            int target;

            if (!int.TryParse(ReadToken(), out target) ||
                target < 1 || target > 1000)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            // dp[sum] stores how many subsets form this sum.
            long[] dp = new long[target + 1];
            dp[0] = 1; // One way to make sum 0: choose no elements.

            for (int i = 0; i < n; i++)
            {
                int value = numbers[i];

                // Go backwards so each array element is used at most once.
                for (int sum = target; sum >= value; sum--)
                {
                    dp[sum] = (dp[sum] + dp[sum - value]) % MOD;
                }
            }

            Console.WriteLine(dp[target]);
        }

        // Time Complexity: O(T * n * target) across all test cases.
        // Extra Space: O(target) for the DP array in each test case.
    }
}
