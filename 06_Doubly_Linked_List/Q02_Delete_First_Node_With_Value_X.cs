// Q02 - Delete the First Node With Value X From a Doubly Linked List
// Input: n, n node values, then target value X.
// Output: Updated list. If X is absent, the original list is printed.

using System;
using System.Text;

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

        for (int i = 0; i < n; i++)
        {
            int value;
            if (!ReadInt(out value)) { Console.WriteLine("INVALID INPUT"); return; }

            Node node = new Node(value);
            node.Prev = tail;
            if (head == null) head = node;
            else tail.Next = node;
            tail = node;
        }

        int target;
        if (!ReadInt(out target)) { Console.WriteLine("INVALID INPUT"); return; }

        Node current = head;
        while (current != null && current.Data != target)
            current = current.Next;

        if (current != null)
        {
            if (current.Prev != null)
                current.Prev.Next = current.Next;
            else
                head = current.Next;

            if (current.Next != null)
                current.Next.Prev = current.Prev;
        }

        PrintList(head);

        // Time Complexity: O(n) to find the first matching node.
        // Deletion after locating the node takes O(1).
        // Extra Space: O(n) for the input list.
    }

    static void PrintList(Node head)
    {
        if (head == null) { Console.WriteLine("EMPTY"); return; }

        StringBuilder result = new StringBuilder();
        while (head != null)
        {
            if (result.Length > 0) result.Append(" ");
            result.Append(head.Data);
            head = head.Next;
        }
        Console.WriteLine(result.ToString());
    }
}
