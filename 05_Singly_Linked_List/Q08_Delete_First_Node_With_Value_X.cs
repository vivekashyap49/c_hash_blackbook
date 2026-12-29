// Q08 - Delete the First Node With Value X
// Input: n, n list values, then target value X.
// Output: Updated list. If X is absent, the original list is printed.
//
// Only the first matching node is deleted.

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

        int target;
        if (!ReadInt(out target))
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        if (head != null && head.Data == target)
            head = head.Next;
        else
        {
            Node current = head;

            while (current != null && current.Next != null)
            {
                if (current.Next.Data == target)
                {
                    current.Next = current.Next.Next;
                    break;
                }

                current = current.Next;
            }
        }

        PrintList(head);

        // Time Complexity: O(n) in the worst case.
        // Extra Space: O(n) for the list; deletion itself uses O(1).
    }

    static void PrintList(Node head)
    {
        if (head == null) { Console.WriteLine("EMPTY"); return; }
        List<int> values = new List<int>();
        while (head != null) { values.Add(head.Data); head = head.Next; }
        Console.WriteLine(string.Join(" ", values));
    }
}
