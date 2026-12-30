using System;

// Input: n, n values, then 1-based k.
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

        Node head = null;
        Node tail = null;

        // Build the doubly linked list.
        for (int i = 0; i < n; i++)
        {
            int value = int.Parse(input[i + 1]);
            Node node = new Node(value);
            node.Prev = tail;

            if (head == null)
                head = node;
            else
                tail.Next = node;

            tail = node;
        }

        int k = int.Parse(input[n + 1]);

        if (k < 1 || k > n)
        {
            Console.WriteLine("INVALID POSITION");
            return;
        }

        Node current = head;
        for (int i = 1; i < k; i++)
            current = current.Next;

        if (current != null)
        {
            if (current.Prev != null)
                current.Prev.Next = current.Next;
            else
                head = current.Next;

            if (current.Next != null)
                current.Next.Prev = current.Prev;
            else
                tail = current.Prev;
        }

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
    }
}

// Time: O(n) including input/output; extra algorithm space: O(1).
