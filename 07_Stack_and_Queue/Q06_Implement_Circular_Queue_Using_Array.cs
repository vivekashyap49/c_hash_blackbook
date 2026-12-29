// Q06 - Implement a Circular Queue Using an Array
// Input:
// capacity
// q
// Then q commands, one command per line:
// ENQUEUE x
// DEQUEUE
// FRONT
// DISPLAY
//
// DISPLAY prints elements from front to rear.

using System;
using System.Text;

class CircularQueue
{
    private int[] items;
    private int front;
    private int rear;
    private int count;

    public CircularQueue(int capacity)
    {
        items = new int[capacity];
        front = 0;
        rear = -1;
        count = 0;
    }

    public bool Enqueue(int value)
    {
        if (count == items.Length)
            return false;

        rear = (rear + 1) % items.Length;
        items[rear] = value;

        if (count == 0)
            front = rear;

        count++;
        return true;
    }

    public bool Dequeue(out int value)
    {
        value = 0;

        if (count == 0)
            return false;

        value = items[front];
        front = (front + 1) % items.Length;
        count--;

        if (count == 0)
        {
            front = 0;
            rear = -1;
        }

        return true;
    }

    public bool Peek(out int value)
    {
        value = 0;

        if (count == 0)
            return false;

        value = items[front];
        return true;
    }

    public string Display()
    {
        if (count == 0)
            return "EMPTY";

        StringBuilder result = new StringBuilder();

        for (int i = 0; i < count; i++)
        {
            int currentIndex = (front + i) % items.Length;

            if (i > 0) result.Append(" ");
            result.Append(items[currentIndex]);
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

        CircularQueue queue = new CircularQueue(capacity);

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
                    Console.WriteLine(queue.Enqueue(value) ? "ENQUEUED" : "OVERFLOW");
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

        // ENQUEUE, DEQUEUE and FRONT: O(1)
        // DISPLAY: O(n)
        // Extra Space: O(capacity)
    }
}
