// Q18 - Remove Duplicates From a Sorted Linked List
// Input: n, followed by n integers in non-decreasing order.
// Output: List containing each distinct value once.
//
// Example: 1 1 2 3 3 becomes 1 2 3.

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
        int previousValue = int.MinValue;

        for (int i = 0; i < n; i++)
        {
            int value;
            if (!ReadInt(out value))
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            if (i > 0 && value < previousValue)
            {
                Console.WriteLine("INPUT MUST BE SORTED");
                return;
            }

            Node node = new Node(value);
            if (head == null) head = node;
            else tail.Next = node;
            tail = node;

            previousValue = value;
        }

        Node current = head;

        while (current != null && current.Next != null)
        {
            if (current.Data == current.Next.Data)
                current.Next = current.Next.Next;
            else
                current = current.Next;
        }

        PrintList(head);

        // Time Complexity: O(n)
        // Extra Space: O(n) for the input list; duplicate removal uses O(1).
    }

    static void PrintList(Node head)
    {
        if (head == null) { Console.WriteLine("EMPTY"); return; }
        List<int> values = new List<int>();
        while (head != null) { values.Add(head.Data); head = head.Next; }
        Console.WriteLine(string.Join(" ", values));
    }
}
