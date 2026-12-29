// Q07 - Implement a Queue Using Two Stacks
// Input:
// q
// Then q commands, one command per line:
// ENQUEUE x
// DEQUEUE
// FRONT
// DISPLAY
//
// A queue follows FIFO: First In, First Out.

using System;
using System.Collections.Generic;
using System.Text;

class QueueUsingStacks
{
    private Stack<int> incoming = new Stack<int>();
    private Stack<int> outgoing = new Stack<int>();

    public void Enqueue(int value)
    {
        incoming.Push(value);
    }

    private void MoveIfRequired()
    {
        // Move elements only when outgoing is empty.
        // This preserves the correct FIFO order.
        if (outgoing.Count == 0)
        {
            while (incoming.Count > 0)
                outgoing.Push(incoming.Pop());
        }
    }

    public bool Dequeue(out int value)
    {
        value = 0;
        MoveIfRequired();

        if (outgoing.Count == 0)
            return false;

        value = outgoing.Pop();
        return true;
    }

    public bool Peek(out int value)
    {
        value = 0;
        MoveIfRequired();

        if (outgoing.Count == 0)
            return false;

        value = outgoing.Peek();
        return true;
    }

    public string Display()
    {
        if (incoming.Count == 0 && outgoing.Count == 0)
            return "EMPTY";

        List<int> values = new List<int>();

        // Stack enumeration starts at the top, which is the queue front here.
        foreach (int value in outgoing)
            values.Add(value);

        // Incoming contains newest first, so read it in reverse.
        int[] pending = incoming.ToArray();

        for (int i = pending.Length - 1; i >= 0; i--)
            values.Add(pending[i]);

        return string.Join(" ", values);
    }
}

class Program
{
    static void Main()
    {
        int q;
        if (!int.TryParse(Console.ReadLine(), out q) || q < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        QueueUsingStacks queue = new QueueUsingStacks();

        for (int i = 0; i < q; i++)
        {
            string line = Console.ReadLine();

            if (line == null)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            string[] parts = line.Split(
                new char[] { ' ', '\t' },
                StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 0)
            {
                Console.WriteLine("INVALID COMMAND");
                continue;
            }

            string command = parts[0].ToUpperInvariant();

            if (command == "ENQUEUE" && parts.Length == 2)
            {
                int value;
                if (!int.TryParse(parts[1], out value))
                    Console.WriteLine("INVALID INPUT");
                else
                {
                    queue.Enqueue(value);
                    Console.WriteLine("ENQUEUED");
                }
            }
            else if (command == "DEQUEUE" && parts.Length == 1)
            {
                int value;
                Console.WriteLine(queue.Dequeue(out value) ? value.ToString() : "EMPTY");
            }
            else if (command == "FRONT" && parts.Length == 1)
            {
                int value;
                Console.WriteLine(queue.Peek(out value) ? value.ToString() : "EMPTY");
            }
            else if (command == "DISPLAY" && parts.Length == 1)
            {
                Console.WriteLine(queue.Display());
            }
            else
            {
                Console.WriteLine("INVALID COMMAND");
            }
        }

        // Enqueue: O(1)
        // Dequeue/Front: amortized O(1); one transfer can take O(n).
        // Extra Space: O(n)
    }
}
