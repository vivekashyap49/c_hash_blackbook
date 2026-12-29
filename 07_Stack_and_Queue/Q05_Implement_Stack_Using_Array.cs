// Q05 - Implement a Stack Using an Array
// Input:
// capacity
// q
// Then q commands, one command per line:
// PUSH x
// POP
// PEEK
// DISPLAY
//
// Output:
// PUSHED / OVERFLOW for PUSH
// Popped value / EMPTY for POP
// Top value / EMPTY for PEEK
// Stack from bottom to top / EMPTY for DISPLAY

using System;
using System.Text;

class ArrayStack
{
    private int[] items;
    private int top;

    public ArrayStack(int capacity)
    {
        items = new int[capacity];
        top = -1;
    }

    public bool Push(int value)
    {
        if (top == items.Length - 1)
            return false;

        items[++top] = value;
        return true;
    }

    public bool Pop(out int value)
    {
        value = 0;

        if (top == -1)
            return false;

        value = items[top--];
        return true;
    }

    public bool Peek(out int value)
    {
        value = 0;

        if (top == -1)
            return false;

        value = items[top];
        return true;
    }

    public string Display()
    {
        if (top == -1)
            return "EMPTY";

        StringBuilder result = new StringBuilder();

        for (int i = 0; i <= top; i++)
        {
            if (i > 0) result.Append(" ");
            result.Append(items[i]);
        }

        return result.ToString();
    }
}

class Program
{
    static void Main()
    {
        int capacity;
        if (!int.TryParse(Console.ReadLine(), out capacity) || capacity < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int q;
        if (!int.TryParse(Console.ReadLine(), out q) || q < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        ArrayStack stack = new ArrayStack(capacity);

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
                    Console.WriteLine(stack.Push(value) ? "PUSHED" : "OVERFLOW");
            }
            else if (command == "POP" && parts.Length == 1)
            {
                int value;
                Console.WriteLine(stack.Pop(out value) ? value.ToString() : "EMPTY");
            }
            else if (command == "PEEK" && parts.Length == 1)
            {
                int value;
                Console.WriteLine(stack.Peek(out value) ? value.ToString() : "EMPTY");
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

        // PUSH, POP and PEEK: O(1)
        // DISPLAY: O(n)
        // Extra Space: O(capacity)
    }
}
