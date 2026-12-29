// Q19 - Merge Two Sorted Singly Linked Lists
// Input:
// n, followed by n sorted values for list A.
// m, followed by m sorted values for list B.
// Output: One merged sorted list.
//
// If values are equal, the node from list A is placed first.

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

        Node headA;
        if (!ReadList(n, out headA))
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int m;
        if (!ReadInt(out m) || m < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        Node headB;
        if (!ReadList(m, out headB))
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        Node mergedHead = MergeSortedLists(headA, headB);
        PrintList(mergedHead);

        // Time Complexity: O(n + m)
        // Extra Space: O(1) for merging; O(n + m) for the input lists.
    }

    static bool ReadList(int count, out Node head)
    {
        head = null;
        Node tail = null;
        int previousValue = 0;

        for (int i = 0; i < count; i++)
        {
            int value;
            if (!ReadInt(out value))
                return false;

            if (i > 0 && value < previousValue)
                return false;

            Node node = new Node(value);
            if (head == null) head = node;
            else tail.Next = node;
            tail = node;

            previousValue = value;
        }

        return true;
    }

    static Node MergeSortedLists(Node first, Node second)
    {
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

        if (first != null)
            tail.Next = first;
        else
            tail.Next = second;

        return dummy.Next;
    }

    static void PrintList(Node head)
    {
        if (head == null) { Console.WriteLine("EMPTY"); return; }
        List<int> values = new List<int>();
        while (head != null) { values.Add(head.Data); head = head.Next; }
        Console.WriteLine(string.Join(" ", values));
    }
}
