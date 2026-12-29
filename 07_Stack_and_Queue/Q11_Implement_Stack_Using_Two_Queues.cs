// Q11 - Implement a Stack Using Two Queues
// Input:
// q
// Then q commands, one command per line:
// PUSH x
// POP
// TOP
// DISPLAY
//
// This version makes PUSH O(n), while POP and TOP are O(1).

using System;
using System.Collections.Generic;

class StackUsingQueues
{
    private Queue<int> mainQueue = new Queue<int>();
    private Queue<int> helperQueue = new Queue<int>();

    public void Push(int value)
    {
        // Put the new value first in helperQueue.
        helperQueue.Enqueue(value);

        // Move older values behind it.
        while (mainQueue.Count > 0)
            helperQueue.Enqueue(mainQueue.Dequeue());

        // Swap the queue references.
        Queue<int> temporary = mainQueue;
        mainQueue = helperQueue;
        helperQueue = temporary;
    }

    public bool Pop(out int value)
    {
        value = 0;

        if (mainQueue.Count == 0)
            return false;

        value = mainQueue.Dequeue();
        return true;
    }

    public bool Top(out int value)
    {
        value = 0;

        if (mainQueue.Count == 0)
            return false;

        value = mainQueue.Peek();
        return true;
    }

    public string Display()
    {
        if (mainQueue.Count == 0)
            return "EMPTY";

        return string.Join(" ", mainQueue);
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

        StackUsingQueues stack = new StackUsingQueues();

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

            if (command == "PUSH" && parts.Length == 2)
            {
                int value;
                if (!int.TryParse(parts[1], out value))
                    Console.WriteLine("INVALID INPUT");
                else
                {
                    stack.Push(value);
                    Console.WriteLine("PUSHED");
                }
            }
            else if (command == "POP" && parts.Length == 1)
            {
                int value;
                Console.WriteLine(stack.Pop(out value) ? value.ToString() : "EMPTY");
            }
            else if (command == "TOP" && parts.Length == 1)
            {
                int value;
                Console.WriteLine(stack.Top(out value) ? value.ToString() : "EMPTY");
            }
            else if (command == "DISPLAY" && parts.Length == 1)
            {
                Console.WriteLine(stack.Display());
            }
            else
            {
                Console.WriteLine("INVALID COMMAND");
            }
        }

        // PUSH: O(n)
        // POP and TOP: O(1)
        // Extra Space: O(n)
    }
}
