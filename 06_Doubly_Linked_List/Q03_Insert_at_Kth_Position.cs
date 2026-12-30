using System;

// Input: n, n values, then 1-based k and x.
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
        int x = int.Parse(input[n + 2]);

        if (k < 1 || k > (long)n + 1)
        {
            Console.WriteLine("INVALID POSITION");
            return;
        }

        Node newNode = new Node(x);

        if (k == 1)
        {
            newNode.Next = head;

            if (head != null)
                head.Prev = newNode;
            else
                tail = newNode;

            head = newNode;
        }
        else
        {
            Node prev = head;
            for (int i = 1; i < k - 1; i++)
                prev = prev.Next;

            newNode.Prev = prev;
            newNode.Next = prev.Next;

            if (prev.Next != null)
                prev.Next.Prev = newNode;
            else
                tail = newNode;

            prev.Next = newNode;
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
