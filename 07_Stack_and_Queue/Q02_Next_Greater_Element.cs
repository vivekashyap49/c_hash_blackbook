using System;
using System.Collections.Generic;

// Input: n, n integers. Find the next strictly greater value on the right.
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
            if (!int.TryParse(input[i + 1], out arr[i]))
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }
        }

        int[] ans = new int[n];
        Stack<int> stack = new Stack<int>();

        // Scan from right to left, keeping useful candidates.
        for (int i = n - 1; i >= 0; i--)
        {
            while (stack.Count > 0 && stack.Peek() <= arr[i])
                stack.Pop();

            ans[i] = stack.Count == 0 ? -1 : stack.Peek();
            stack.Push(arr[i]);
        }

        Console.WriteLine(string.Join(" ", ans));
    }
}

// Time: O(n); space: O(n).
