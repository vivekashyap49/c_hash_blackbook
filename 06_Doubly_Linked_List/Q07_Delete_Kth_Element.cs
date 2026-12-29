// Q07 - Delete the Kth Element From a Doubly Linked List (1-based)
// Input: n, n node values, then k.
// Valid positions: 1 through n.
// Output: Updated list, or INVALID POSITION.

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

        int k;
        if (!ReadInt(out k)) { Console.WriteLine("INVALID INPUT"); return; }

        if (k < 1 || k > n)
        {
            Console.WriteLine("INVALID POSITION");
            return;
        }

        Node current = head;
        for (int position = 1; position < k; position++)
            current = current.Next;

        if (current.Prev != null)
            current.Prev.Next = current.Next;
        else
            head = current.Next;

        if (current.Next != null)
            current.Next.Prev = current.Prev;

        PrintList(head);

        // Time Complexity: O(n) to reach the kth node.
        // Once found, deletion takes O(1).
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
