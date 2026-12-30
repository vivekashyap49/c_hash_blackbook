using System;

// Input: capacity, q, then PUSH x / POP / PEEK / DISPLAY.
class Solution
{
    static void Main(string[] args)
    {
        if (!int.TryParse(Console.ReadLine(), out int capacity) || capacity < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        if (!int.TryParse(Console.ReadLine(), out int q) || q < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int[] arr = new int[capacity];
        int top = -1;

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
                else if (top == capacity - 1)
                    Console.WriteLine("OVERFLOW");
                else
                {
                    arr[++top] = x;
                    Console.WriteLine("PUSHED");
                }
            }
            else if (cmd == "POP" && parts.Length == 1)
            {
                if (top == -1)
                    Console.WriteLine("EMPTY");
                else
                    Console.WriteLine(arr[top--]);
            }
            else if (cmd == "PEEK" && parts.Length == 1)
            {
                if (top == -1)
                    Console.WriteLine("EMPTY");
                else
                    Console.WriteLine(arr[top]);
            }
            else if (cmd == "DISPLAY" && parts.Length == 1)
            {
                if (top == -1)
                    Console.WriteLine("EMPTY");
                else
                {
                    for (int j = 0; j <= top; j++)
                    {
                        if (j > 0)
                            Console.Write(" ");

                        Console.Write(arr[j]);
                    }
                    Console.WriteLine();
                }
            }
            else
                Console.WriteLine("INVALID COMMAND");
        }
    }
}

// Push/Pop/Peek: O(1); Display: O(n); space: O(capacity).
