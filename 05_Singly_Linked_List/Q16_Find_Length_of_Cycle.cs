using System;

// Input: n, n values, then zero-based cycleIndex. Output cycle length.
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

        Node[] nodes = new Node[n];

        for (int i = 0; i < n; i++)
        {
            nodes[i] = new Node(int.Parse(input[index++]));

            if (i > 0)
                nodes[i - 1].Next = nodes[i];
        }

        int cycleIndex = int.Parse(input[index++]);

        if (cycleIndex < -1 || cycleIndex >= n)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        if (cycleIndex >= 0)
            nodes[n - 1].Next = nodes[cycleIndex];

        Node head = n == 0 ? null : nodes[0];

        Node slow = head;
        Node fast = head;
        bool cycle = false;

        // Floyd's cycle detection.
        while (fast != null && fast.Next != null)
        {
            slow = slow.Next;
            fast = fast.Next.Next;

            if (slow == fast)
            {
                cycle = true;
                break;
            }
        }

        int length = 0;

        if (cycle)
        {
            length = 1;
            Node curr = slow.Next;

            while (curr != slow)
            {
                length++;
                curr = curr.Next;
            }
        }

        Console.WriteLine(length);
    }
}

// Time: O(n); extra detection space: O(1).
