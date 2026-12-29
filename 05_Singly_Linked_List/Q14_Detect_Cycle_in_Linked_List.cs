// Q14 - Detect a Cycle in a Singly Linked List
// Input: n, n node values, then cycleIndex.
// cycleIndex is 0-based; -1 means there is no cycle.
// Output: true if a cycle exists, otherwise false.
//
// Floyd's slow-and-fast pointer algorithm is used.

using System;
using System.Collections.Generic;

class Node
{
    public int Data;
    public Node Next;
    public Node(int data) { Data = data; }
}

class Program
{
    static string[] tokens = new string[0];
    static int tokenIndex = 0;

    static string ReadToken()
    {
        while (tokenIndex >= tokens.Length)
        {
            string line = Console.ReadLine();
            if (line == null) return null;
            tokens = line.Split(new char[] { ' ', '\t' },
                StringSplitOptions.RemoveEmptyEntries);
            tokenIndex = 0;
        }
        return tokens[tokenIndex++];
    }

    static bool ReadInt(out int value) { return int.TryParse(ReadToken(), out value); }

    static void Main()
    {
        int n;
        if (!ReadInt(out n) || n < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        Node[] nodes = new Node[n];

        for (int i = 0; i < n; i++)
        {
            int value;
            if (!ReadInt(out value))
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            nodes[i] = new Node(value);
            if (i > 0)
                nodes[i - 1].Next = nodes[i];
        }

        int cycleIndex;
        if (!ReadInt(out cycleIndex) ||
            cycleIndex < -1 || cycleIndex >= n)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        if (n > 0 && cycleIndex >= 0)
            nodes[n - 1].Next = nodes[cycleIndex];

        Console.WriteLine(HasCycle(n == 0 ? null : nodes[0]) ? "true" : "false");

        // Time Complexity: O(n)
        // Extra Space: O(n) to construct the test list; detection uses O(1).
    }

    static bool HasCycle(Node head)
    {
        Node slow = head;
        Node fast = head;

        while (fast != null && fast.Next != null)
        {
            slow = slow.Next;
            fast = fast.Next.Next;

            if (slow == fast)
                return true;
        }

        return false;
    }
}
