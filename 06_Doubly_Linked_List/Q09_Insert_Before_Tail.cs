using System;

// Input: n, n values, then new value. Empty list has no tail.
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

        int x = int.Parse(input[n + 1]);

        if (tail == null)
        {
            Console.WriteLine("INVALID POSITION");
            return;
        }

        Node newNode = new Node(x);
        newNode.Prev = tail.Prev;
        newNode.Next = tail;

        if (tail.Prev != null)
            tail.Prev.Next = newNode;
        else
            head = newNode;

        tail.Prev = newNode;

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

// Time: O(1) insertion after building; O(n) including input/output.
