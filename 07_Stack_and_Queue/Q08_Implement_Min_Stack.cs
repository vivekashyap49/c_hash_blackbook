using System;
using System.Collections.Generic;

// Input: q, then PUSH x / POP / TOP / GETMIN / DISPLAY.
class Solution
{
    static void Main(string[] args)
    {
        if (!int.TryParse(Console.ReadLine(), out int q) || q < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        Stack<int> stack = new Stack<int>();
        Stack<int> mins = new Stack<int>();

        for (int i = 0; i < q; i++)
        {
            string line = Console.ReadLine();

            if (line == null)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            string[] parts = line.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 0)
            {
                Console.WriteLine("INVALID COMMAND");
                continue;
            }

            string cmd = parts[0].ToUpperInvariant();

            if (cmd == "PUSH" && parts.Length == 2)
            {
                if (!int.TryParse(parts[1], out int x))
                    Console.WriteLine("INVALID INPUT");
                else
                {
                    stack.Push(x);

                    // Keep duplicate minimums as well.
                    if (mins.Count == 0 || x <= mins.Peek())
                        mins.Push(x);

                    Console.WriteLine("PUSHED");
                }
            }
            else if (cmd == "POP" && parts.Length == 1)
            {
                if (stack.Count == 0)
                    Console.WriteLine("EMPTY");
                else
                {
                    int x = stack.Pop();

                    if (x == mins.Peek())
                        mins.Pop();

                    Console.WriteLine(x);
                }
            }
            else if (cmd == "TOP" && parts.Length == 1)
            {
                if (stack.Count == 0)
                    Console.WriteLine("EMPTY");
                else
                    Console.WriteLine(stack.Peek());
            }
            else if (cmd == "GETMIN" && parts.Length == 1)
            {
                if (mins.Count == 0)
                    Console.WriteLine("EMPTY");
                else
                    Console.WriteLine(mins.Peek());
            }
            else if (cmd == "DISPLAY" && parts.Length == 1)
            {
                Console.WriteLine(stack.Count == 0 ? "EMPTY" : string.Join(" ", stack));
            }
            else
                Console.WriteLine("INVALID COMMAND");
        }
    }
}

// Push/Pop/Top/GetMin: O(1) amortized; Display: O(n); space: O(n).
