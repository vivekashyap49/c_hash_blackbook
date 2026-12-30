using System;

// Input: n followed by n sorted values.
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
            if (tail != null && value < tail.Data)
            {
                Console.WriteLine("INPUT MUST BE SORTED");
                return;
            }

            Node node = new Node(value);
            node.Prev = tail;

            if (head == null)
                head = node;
            else
                tail.Next = node;

            tail = node;
        }

        Node current = head;

        while (current != null && current.Next != null)
        {
            if (current.Data == current.Next.Data)
            {
                current.Next = current.Next.Next;

                if (current.Next != null)
                    current.Next.Prev = current;
                else
                    tail = current;
            }
            else
                current = current.Next;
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
