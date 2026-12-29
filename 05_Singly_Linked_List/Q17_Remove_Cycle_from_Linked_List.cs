// Q17 - Remove a Cycle From a Linked List
// Input: n, n node values, then cycleIndex.
// cycleIndex is 0-based; -1 means there is no cycle.
// Output: The list after removing the cycle.
//
// First find the cycle's entry node. Then find the node whose Next points
// back to that entry and set its Next to null.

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

        Node head = n == 0 ? null : nodes[0];
        RemoveCycle(head);
        PrintList(head);

        // Time Complexity: O(n)
        // Extra Space: O(n) to construct the test list; cycle removal uses O(1).
    }

    static void RemoveCycle(Node head)
    {
        Node entry = FindCycleStart(head);

        if (entry == null)
            return;

        Node lastNodeInCycle = entry;

        while (lastNodeInCycle.Next != entry)
            lastNodeInCycle = lastNodeInCycle.Next;

        lastNodeInCycle.Next = null;
    }

    static Node FindCycleStart(Node head)
    {
        Node slow = head;
        Node fast = head;

        while (fast != null && fast.Next != null)
        {
            slow = slow.Next;
            fast = fast.Next.Next;

            if (slow == fast)
            {
                slow = head;

                while (slow != fast)
                {
                    slow = slow.Next;
                    fast = fast.Next;
                }

                return slow;
            }
        }

        return null;
    }

    static void PrintList(Node head)
    {
        if (head == null) { Console.WriteLine("EMPTY"); return; }
        List<int> values = new List<int>();
        while (head != null) { values.Add(head.Data); head = head.Next; }
        Console.WriteLine(string.Join(" ", values));
    }
}
