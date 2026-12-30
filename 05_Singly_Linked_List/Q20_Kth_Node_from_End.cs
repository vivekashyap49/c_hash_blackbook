using System;

// Input: n, n values, then k (1-based from the end).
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

        if (k < 1 || k > n)
        {
            Console.WriteLine("INVALID POSITION");
            return;
        }

        Node slow = head;
        Node fast = head;

        // Maintain a gap of k nodes.
        for (int i = 0; i < k; i++)
            fast = fast.Next;

        while (fast != null)
        {
            slow = slow.Next;
            fast = fast.Next;
        }

        Console.WriteLine(slow.Data);
    }
}

// Time: O(n); extra algorithm space: O(1).
