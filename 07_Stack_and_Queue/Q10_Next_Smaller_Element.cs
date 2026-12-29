// Q10 - Next Smaller Element to the Right
// Input: n, followed by n integers.
// Output: For each element, its first strictly smaller element on the right.
// If no smaller element exists, print -1.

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
            // Current number is the next smaller number for all larger
            // unresolved elements on top of the stack.
            while (indices.Count > 0 && numbers[indices.Peek()] > numbers[i])
            {
                int previousIndex = indices.Pop();
                answer[previousIndex] = numbers[i];
            }

            indices.Push(i);
        }

        Console.WriteLine(string.Join(" ", answer));

        // Time Complexity: O(n)
        // Extra Space: O(n)
    }
}
