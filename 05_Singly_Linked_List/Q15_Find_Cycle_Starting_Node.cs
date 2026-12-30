using System;

// Input: n, n values, then zero-based cycleIndex. Output entry index.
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

        if (!cycle)
        {
            Console.WriteLine("NO CYCLE");
            return;
        }

        slow = head;

        // Both pointers meet at the start of the cycle.
        while (slow != fast)
        {
            slow = slow.Next;
            fast = fast.Next;
        }

        int answer = 0;
        Node curr = head;

        while (curr != slow)
        {
            curr = curr.Next;
            answer++;
        }

        Console.WriteLine(answer);
    }
}

// Time: O(n); extra detection space: O(1).
