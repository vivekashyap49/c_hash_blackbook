// Q03 - Insert a Node at the Kth Position (1-based)
// Input: n, n node values, then k and x.
// Valid positions: 1 through n + 1.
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
            if (head != null) head.Prev = newNode;
            head = newNode;
        }
        else
        {
            Node current = head;

            for (int position = 1; position < k - 1; position++)
                current = current.Next;

            newNode.Next = current.Next;
            newNode.Prev = current;

            if (current.Next != null)
                current.Next.Prev = newNode;

            current.Next = newNode;
        }

        PrintList(head);

        // Time Complexity: O(n) to reach position k.
        // Extra Space: O(n) for the input list; insertion uses O(1).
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
