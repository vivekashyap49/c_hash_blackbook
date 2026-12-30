using System;

// Input: capacity, q, then ENQUEUE x / DEQUEUE / FRONT / DISPLAY.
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
        int front = 0;
        int rear = 0;
        int count = 0;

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
                else if (count == capacity)
                    Console.WriteLine("OVERFLOW");
                else
                {
                    arr[rear] = x;
                    rear = (rear + 1) % capacity;
                    count++;
                    Console.WriteLine("ENQUEUED");
                }
            }
            else if (cmd == "DEQUEUE" && parts.Length == 1)
            {
                if (count == 0)
                    Console.WriteLine("EMPTY");
                else
                {
                    Console.WriteLine(arr[front]);
                    front = (front + 1) % capacity;
                    count--;
                }
            }
            else if (cmd == "FRONT" && parts.Length == 1)
            {
                if (count == 0)
                    Console.WriteLine("EMPTY");
                else
                    Console.WriteLine(arr[front]);
            }
            else if (cmd == "DISPLAY" && parts.Length == 1)
            {
                if (count == 0)
                    Console.WriteLine("EMPTY");
                else
                {
                    int pos = front;

                    for (int j = 0; j < count; j++)
                    {
                        if (j > 0)
                            Console.Write(" ");

                        Console.Write(arr[pos]);
                        pos = (pos + 1) % capacity;
                    }
                    Console.WriteLine();
                }
            }
            else
                Console.WriteLine("INVALID COMMAND");
        }
    }
}

// Enqueue/Dequeue/Front: O(1); Display: O(n); space: O(capacity).
