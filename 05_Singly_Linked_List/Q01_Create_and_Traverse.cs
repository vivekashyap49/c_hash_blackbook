// Q01 - Create and Traverse a Singly Linked List
// Input: n, followed by n integers.
// Output: List values from head to tail, separated by spaces.
// If n = 0, print EMPTY.

using System;
using System.Collections.Generic;

class Node
{
    public int Data;
    public Node Next;

    public Node(int data)
    {
        Data = data;
        Next = null;
    }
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
            if (line == null)
                return null;

            tokens = line.Split(new char[] { ' ', '\t' },
                StringSplitOptions.RemoveEmptyEntries);
            tokenIndex = 0;
        }

        return tokens[tokenIndex++];
    }

    static bool ReadInt(out int value)
    {
        return int.TryParse(ReadToken(), out value);
    }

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

            Node newNode = new Node(value);

            if (head == null)
                head = newNode;
            else
                tail.Next = newNode;

            tail = newNode;
        }

        PrintList(head);

        // Time Complexity: O(n)
        // Extra Space: O(n) for the linked list.
    }

    static void PrintList(Node head)
    {
        if (head == null)
        {
            Console.WriteLine("EMPTY");
            return;
        }

        List<int> values = new List<int>();

        while (head != null)
        {
            values.Add(head.Data);
            head = head.Next;
        }

        Console.WriteLine(string.Join(" ", values));
    }
}
