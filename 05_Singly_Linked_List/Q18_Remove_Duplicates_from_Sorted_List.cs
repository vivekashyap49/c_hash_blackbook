using System;

// Input: n followed by n sorted integers.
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
            if (tail != null && value < tail.Data)
            {
                Console.WriteLine("INPUT MUST BE SORTED");
                return;
            }

            Node node = new Node(value);

            if (head == null)
                head = node;
            else
                tail.Next = node;

            tail = node;
        }

        Node curr = head;

        while (curr != null && curr.Next != null)
        {
            if (curr.Data == curr.Next.Data)
                curr.Next = curr.Next.Next;
            else
                curr = curr.Next;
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
