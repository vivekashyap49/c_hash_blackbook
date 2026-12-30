using System;
using System.Collections.Generic;

// Input: q, then ENQUEUE x / DEQUEUE / FRONT / DISPLAY.
class Solution
{
    static void Main(string[] args)
    {
        if (!int.TryParse(Console.ReadLine(), out int q) || q < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        Stack<int> incoming = new Stack<int>();
        Stack<int> outgoing = new Stack<int>();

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

            if (cmd == "ENQUEUE" && parts.Length == 2)
            {
                if (!int.TryParse(parts[1], out int x))
                    Console.WriteLine("INVALID INPUT");
                else
                {
                    incoming.Push(x);
                    Console.WriteLine("ENQUEUED");
                }
            }
            else if ((cmd == "DEQUEUE" || cmd == "FRONT") && parts.Length == 1)
            {
                // Move elements only when the outgoing stack is empty.
                if (outgoing.Count == 0)
                {
                    while (incoming.Count > 0)
                        outgoing.Push(incoming.Pop());
                }

                if (outgoing.Count == 0)
                    Console.WriteLine("EMPTY");
                else if (cmd == "DEQUEUE")
                    Console.WriteLine(outgoing.Pop());
                else
                    Console.WriteLine(outgoing.Peek());
            }
            else if (cmd == "DISPLAY" && parts.Length == 1)
            {
                if (incoming.Count == 0 && outgoing.Count == 0)
                    Console.WriteLine("EMPTY");
                else
                {
                    List<int> values = new List<int>(outgoing);
                    int[] pending = incoming.ToArray();

                    for (int j = pending.Length - 1; j >= 0; j--)
                        values.Add(pending[j]);

                    Console.WriteLine(string.Join(" ", values));
                }
            }
            else
                Console.WriteLine("INVALID COMMAND");
        }
    }
}

// Enqueue: O(1) amortized; Dequeue/Front: O(1) amortized; Display: O(n); space: O(n).
