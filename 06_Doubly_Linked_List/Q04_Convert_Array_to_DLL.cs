using System;

// Input: n, then n array elements. Convert to DLL and print both directions.
class Node
{
    public int Data;
    public Node Prev;
    public Node Next;

    public Node(int data)
    {
        Data = data;
    }
}

class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int n = int.Parse(input[0]);

        if (n < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int[] arr = new int[n];

        for (int i = 0; i < n; i++)
            arr[i] = int.Parse(input[i + 1]);

        Node head = null;
        Node tail = null;

        // Build the doubly linked list.
        for (int i = 0; i < n; i++)
        {
            int value = arr[i];
            Node node = new Node(value);
            node.Prev = tail;

            if (head == null)
                head = node;
            else
                tail.Next = node;

            tail = node;
        }

        Console.Write("Forward: ");
        if (head == null)
            Console.WriteLine("EMPTY");
        else
        {
            Node curr = head;

            while (curr != null)
            {
                Console.Write(curr.Data);
                if (curr.Next != null)
                    Console.Write(" ");

                curr = curr.Next;
            }

            Console.WriteLine();
        }

        Console.Write("Backward: ");

        if (tail == null)
            Console.WriteLine("EMPTY");
        else
        {
            Node curr = tail;

            while (curr != null)
            {
                Console.Write(curr.Data);
                if (curr.Prev != null)
                    Console.Write(" ");

                curr = curr.Prev;
            }

            Console.WriteLine();
        }
    }
}

// Time: O(n); space: O(n) for the array and list.
