using System;

// Input: n, n sorted values, m, m sorted values.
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

        Node first;
        if (!BuildSortedList(input, ref index, n, out first))
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int m = int.Parse(input[index++]);
        if (m < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        Node second;
        if (!BuildSortedList(input, ref index, m, out second))
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        // Merge by reusing the original nodes.
        Node dummy = new Node(0);
        Node tail = dummy;

        while (first != null && second != null)
        {
            if (first.Data <= second.Data)
            {
                tail.Next = first;
                first = first.Next;
            }
            else
            {
                tail.Next = second;
                second = second.Next;
            }

            tail = tail.Next;
        }

        tail.Next = first != null ? first : second;
        Node head = dummy.Next;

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

    static bool BuildSortedList(string[] input, ref int index, int n, out Node head)
    {
        head = null;
        Node tail = null;

        for (int i = 0; i < n; i++)
        {
            int value = int.Parse(input[index++]);
            if (tail != null && value < tail.Data)
                return false;

            Node node = new Node(value);

            if (head == null)
                head = node;
            else
                tail.Next = node;

            tail = node;
        }

        return true;
    }
}

// Time: O(n+m); extra merging space: O(1).
