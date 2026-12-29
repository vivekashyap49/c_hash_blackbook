// Q04 - Insert at the Kth Position (1-based)
// Input: n, n list values, then position k and value x.
// Valid positions are 1 through n + 1.
// Output: Updated list, or INVALID POSITION.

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

        int k, x;
        if (!ReadInt(out k) || !ReadInt(out x))
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        if (k < 1 || k > n + 1)
        {
            Console.WriteLine("INVALID POSITION");
            return;
        }

        Node newNode = new Node(x);

        if (k == 1)
        {
            newNode.Next = head;
            head = newNode;
        }
        else
        {
            Node current = head;
            for (int position = 1; position < k - 1; position++)
                current = current.Next;

            newNode.Next = current.Next;
            current.Next = newNode;
        }

        PrintList(head);

        // Time Complexity: O(n) to find the position.
        // Extra Space: O(n) for the list; insertion itself uses O(1).
    }

    static void PrintList(Node head)
    {
        if (head == null) { Console.WriteLine("EMPTY"); return; }
        List<int> values = new List<int>();
        while (head != null) { values.Add(head.Data); head = head.Next; }
        Console.WriteLine(string.Join(" ", values));
    }
}
