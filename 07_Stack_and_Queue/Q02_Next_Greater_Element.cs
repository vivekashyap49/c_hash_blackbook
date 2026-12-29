// Q02 - Next Greater Element to the Right
// Input: n, followed by n integers.
// Output: For each element, its first strictly greater element on the right.
// If no greater element exists, print -1.
//
// Example:
// Input:
// 4
// 4 5 2 10
// Output:
// 5 10 10 -1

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

        int[] numbers = new int[n];
        for (int i = 0; i < n; i++)
        {
            if (!int.TryParse(tokens[index++], out numbers[i]))
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }
        }

        int[] answer = new int[n];
        for (int i = 0; i < n; i++)
            answer[i] = -1;

        Stack<int> indices = new Stack<int>();

        for (int i = 0; i < n; i++)
        {
            // Resolve all earlier elements smaller than the current element.
            while (indices.Count > 0 && numbers[indices.Peek()] < numbers[i])
            {
                int previousIndex = indices.Pop();
                answer[previousIndex] = numbers[i];
            }

            indices.Push(i);
        }

        Console.WriteLine(string.Join(" ", answer));

        // Time Complexity: O(n). Each index is pushed and popped at most once.
        // Extra Space: O(n) for the answer and stack.
    }
}
