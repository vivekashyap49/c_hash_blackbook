using System;

// Input: n, n values, then 1-based k and new value.
class Node
{
    public int Data;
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
        int index = 0;
        int n = int.Parse(input[index++]);
        if (n < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        Node head = null;
        Node tail = null;

        // Create the linked list.
        for (int i = 0; i < n; i++)
        {
            int value = int.Parse(input[index++]);
            Node node = new Node(value);

            if (head == null)
                head = node;
            else
                tail.Next = node;

            tail = node;
        }

        int k = int.Parse(input[index++]);
        int x = int.Parse(input[index++]);

        if (k < 1 || k > (long)n + 1)
        {
            Console.WriteLine("INVALID POSITION");
            return;
        }

        Node newNode = new Node(x);

        if (k == 1)
        {
            newNode.Next = head;
            head = newNode;
        }
        else
        {
            Node prev = head;
            for (int i = 1; i < k - 1; i++)
                prev = prev.Next;

            newNode.Next = prev.Next;
            prev.Next = newNode;
        }

        // Traverse and print the list.
        if (head == null)
            Console.WriteLine("EMPTY");
        else
        {
            Node current = head;

            while (current != null)
            {
                Console.Write(current.Data);
                if (current.Next != null)
                    Console.Write(" ");

                current = current.Next;
            }

            Console.WriteLine();
        }
    }
}

// Time: O(n); extra algorithm space: O(1).
