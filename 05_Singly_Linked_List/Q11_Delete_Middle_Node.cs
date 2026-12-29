// Q11 - Delete the Middle Node
// Input: n, followed by n integers.
// Output: Updated list.
//
// For an even number of nodes, the SECOND middle node is deleted.
// A list with zero or one node becomes EMPTY.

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

        Node head = null;
        Node tail = null;

        for (int i = 0; i < n; i++)
        {
            int value;
            if (!ReadInt(out value))
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            Node node = new Node(value);
            if (head == null) head = node;
            else tail.Next = node;
            tail = node;
        }

        if (head == null || head.Next == null)
            head = null;
        else
        {
            Node slow = head;
            Node fast = head;
            Node previousSlow = null;

            while (fast != null && fast.Next != null)
            {
                previousSlow = slow;
                slow = slow.Next;
                fast = fast.Next.Next;
            }

            // previousSlow is the node immediately before the middle.
            previousSlow.Next = slow.Next;
        }

        PrintList(head);

        // Time Complexity: O(n)
        // Extra Space: O(1) for deletion; O(n) for the input list.
    }

    static void PrintList(Node head)
    {
        if (head == null) { Console.WriteLine("EMPTY"); return; }
        List<int> values = new List<int>();
        while (head != null) { values.Add(head.Data); head = head.Next; }
        Console.WriteLine(string.Join(" ", values));
    }
}
