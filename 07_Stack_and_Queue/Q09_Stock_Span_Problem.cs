using System;
using System.Collections.Generic;

// Input: n, n nonnegative stock prices.
class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);

        if (input.Length == 0 || !int.TryParse(input[0], out int n) ||
            n < 0 || input.Length - 1 < n)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int[] arr = new int[n];

        for (int i = 0; i < n; i++)
        {
            if (!int.TryParse(input[i + 1], out arr[i]) || arr[i] < 0)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }
        }

        int[] span = new int[n];
        Stack<int> stack = new Stack<int>();

        for (int i = 0; i < n; i++)
        {
            // Remove days with prices no greater than today's.
            while (stack.Count > 0 && arr[stack.Peek()] <= arr[i])
                stack.Pop();

            span[i] = stack.Count == 0 ? i + 1 : i - stack.Peek();
            stack.Push(i);
        }

        Console.WriteLine(string.Join(" ", span));
    }
}

// Time: O(n); space: O(n).
