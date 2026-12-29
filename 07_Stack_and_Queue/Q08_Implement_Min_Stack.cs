// Q08 - Implement a Stack That Can Return Its Minimum in O(1)
// Input:
// q
// Then q commands, one command per line:
// PUSH x
// POP
// TOP
// GETMIN
// DISPLAY
//
// GETMIN returns the smallest value currently present in the stack.

using System;
using System.Collections.Generic;

class MinStack
{
    private Stack<int> values = new Stack<int>();
    private Stack<int> minimums = new Stack<int>();

    public void Push(int value)
    {
        values.Push(value);

        // Store duplicate minimums too, so removing one does not lose the next.
        if (minimums.Count == 0 || value <= minimums.Peek())
            minimums.Push(value);
    }

    public bool Pop(out int value)
    {
        value = 0;

        if (values.Count == 0)
            return false;

        value = values.Pop();

        if (value == minimums.Peek())
            minimums.Pop();

        return true;
    }

    public bool Top(out int value)
    {
        value = 0;

        if (values.Count == 0)
            return false;

        value = values.Peek();
        return true;
    }

    public bool GetMinimum(out int value)
    {
        value = 0;

        if (minimums.Count == 0)
            return false;

        value = minimums.Peek();
        return true;
    }

    public string Display()
    {
        if (values.Count == 0)
            return "EMPTY";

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

        MinStack stack = new MinStack();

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
            else if (command == "GETMIN" && parts.Length == 1)
            {
                int value;
                Console.WriteLine(stack.GetMinimum(out value) ? value.ToString() : "EMPTY");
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

        // PUSH, POP, TOP and GETMIN: O(1)
        // Extra Space: O(n) for values and minimums.
    }
}
