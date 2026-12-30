// Q11 - Find Unique Pairs With a Given Sum in a Sorted Doubly Linked List
// Input: n, n values in non-decreasing order, then target sum.
// Output: Each unique value pair on a separate line, or NO PAIR.
//
// Two pointers are used: one at the head and one at the tail.

using System;
using System.Collections.Generic;

class Node
{
    public int Data;
    public Node Prev;
    public Node Next;
    public Node(int data) { Data = data; }
}

class Program
{
    static string[] tokens;
    static int tokenIndex;

    static bool ReadInt(out int value)
    {
        value = 0;
        return tokenIndex < tokens.Length &&
               int.TryParse(tokens[tokenIndex++], out value);
    }

    static void Main()
    {
        tokens = Console.In.ReadToEnd().Split((char[])null,
            StringSplitOptions.RemoveEmptyEntries);
        tokenIndex = 0;

        int n;
        if (!ReadInt(out n) || n < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        Node head = null, tail = null;
        int previousValue = 0;

        for (int i = 0; i < n; i++)
        {
            int value;
            if (!ReadInt(out value)) { Console.WriteLine("INVALID INPUT"); return; }

            if (i > 0 && value < previousValue)
            {
                Console.WriteLine("INPUT MUST BE SORTED");
                return;
            }

            Node node = new Node(value);
            node.Prev = tail;
            if (head == null) head = node;
            else tail.Next = node;
            tail = node;

            previousValue = value;
        }

        int target;
        if (!ReadInt(out target)) { Console.WriteLine("INVALID INPUT"); return; }

        List<string> pairs = new List<string>();
        Node left = head;
        Node right = tail;

        // Skipping duplicate groups can make the pointers cross by more
        // than one node. Sorted values also detect that crossing.
        while (left != null && right != null &&
               left != right && left != right.Next &&
               left.Data <= right.Data)
        {
            long sum = (long)left.Data + right.Data;

            if (sum == target)
            {
                int leftValue = left.Data;
                int rightValue = right.Data;
                pairs.Add(leftValue + " " + rightValue);

                // Skip repeated values so each value pair is printed once.
                while (left != null && left.Data == leftValue)
                    left = left.Next;

                while (right != null && right.Data == rightValue)
                    right = right.Prev;
            }
            else if (sum < target)
            {
                int valueToSkip = left.Data;
                while (left != null && left.Data == valueToSkip)
                    left = left.Next;
            }
            else
            {
                int valueToSkip = right.Data;
                while (right != null && right.Data == valueToSkip)
                    right = right.Prev;
            }
        }

        if (pairs.Count == 0)
            Console.WriteLine("NO PAIR");
        else
            Console.WriteLine(string.Join(Environment.NewLine, pairs));

        // Time Complexity: O(n)
        // Extra Space: O(p) for the output pairs; O(1) auxiliary pointer space.
    }
}
