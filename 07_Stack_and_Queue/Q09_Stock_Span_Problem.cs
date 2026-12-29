// Q09 - Stock Span Problem
// Input: n, followed by n daily stock prices.
// Output: Span of each day.
//
// The span is the number of consecutive days ending today
// for which the price was less than or equal to today's price.

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string[] tokens = Console.In.ReadToEnd().Split(
            new char[] { ' ', '\n', '\r', '\t' },
            StringSplitOptions.RemoveEmptyEntries);

        int index = 0;
        int n;

        if (tokens.Length == 0 || !int.TryParse(tokens[index++], out n) || n < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        if (tokens.Length - index < n)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int[] prices = new int[n];
        for (int i = 0; i < n; i++)
        {
            if (!int.TryParse(tokens[index++], out prices[i]) || prices[i] < 0)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }
        }

        int[] span = new int[n];
        Stack<int> indices = new Stack<int>();

        for (int i = 0; i < n; i++)
        {
            // Remove previous days whose price is not greater than today's.
            while (indices.Count > 0 && prices[indices.Peek()] <= prices[i])
                indices.Pop();

            // If no greater previous price exists, span includes all days so far.
            span[i] = indices.Count == 0 ? i + 1 : i - indices.Peek();

            indices.Push(i);
        }

        Console.WriteLine(string.Join(" ", span));

        // Time Complexity: O(n). Each day index is pushed and popped at most once.
        // Extra Space: O(n)
    }
}
