using System;

// Input: n, n values, then zero-based cycleIndex. Remove cycle before printing.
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

        if (cycle)
        {
            slow = head;

            // Both pointers meet at the start of the cycle.
            while (slow != fast)
            {
                slow = slow.Next;
                fast = fast.Next;
            }

            Node last = slow;
            while (last.Next != slow)
                last = last.Next;

            last.Next = null;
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

// Time: O(n); extra removal space: O(1).
