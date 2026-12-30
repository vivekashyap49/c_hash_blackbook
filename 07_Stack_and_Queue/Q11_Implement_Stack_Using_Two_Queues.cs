using System;
using System.Collections.Generic;

// Input: q, then PUSH x / POP / TOP / DISPLAY.
class Solution
{
    static void Main(string[] args)
    {
        if (!int.TryParse(Console.ReadLine(), out int q) || q < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        Queue<int> first = new Queue<int>();
        Queue<int> second = new Queue<int>();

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
                    // Put the newest value ahead of all older values.
                    second.Enqueue(x);

                    while (first.Count > 0)
                        second.Enqueue(first.Dequeue());

                    Queue<int> temp = first;
                    first = second;
                    second = temp;
                    Console.WriteLine("PUSHED");
                }
            }
            else if (cmd == "POP" && parts.Length == 1)
            {
                if (first.Count == 0)
                    Console.WriteLine("EMPTY");
                else
                    Console.WriteLine(first.Dequeue());
            }
            else if (cmd == "TOP" && parts.Length == 1)
            {
                if (first.Count == 0)
                    Console.WriteLine("EMPTY");
                else
                    Console.WriteLine(first.Peek());
            }
            else if (cmd == "DISPLAY" && parts.Length == 1)
            {
                Console.WriteLine(first.Count == 0 ? "EMPTY" : string.Join(" ", first));
            }
            else
                Console.WriteLine("INVALID COMMAND");
        }
    }
}

// Push: O(n); Pop/Top: O(1); Display: O(n); space: O(n).
