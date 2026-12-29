// Q04 - Convert an Array to a Doubly Linked List
// Input: n, followed by n array elements.
// Output: The resulting doubly linked list in both directions.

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

        int[] values = new int[n];
        for (int i = 0; i < n; i++)
        {
            if (!ReadInt(out values[i]))
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }
        }

        Node head = null, tail = null;

        for (int i = 0; i < values.Length; i++)
        {
            Node node = new Node(values[i]);
            node.Prev = tail;

            if (head == null) head = node;
            else tail.Next = node;

            tail = node;
        }

        Console.WriteLine("Forward: " + BuildForward(head));
        Console.WriteLine("Backward: " + BuildBackward(tail));

        // Time Complexity: O(n)
        // Extra Space: O(n) for the array and O(n) for the new linked list.
    }

    static string BuildForward(Node head)
    {
        if (head == null) return "EMPTY";
        StringBuilder result = new StringBuilder();

        while (head != null)
        {
            if (result.Length > 0) result.Append(" ");
            result.Append(head.Data);
            head = head.Next;
        }
        return result.ToString();
    }

    static string BuildBackward(Node tail)
    {
        if (tail == null) return "EMPTY";
        StringBuilder result = new StringBuilder();

        while (tail != null)
        {
            if (result.Length > 0) result.Append(" ");
            result.Append(tail.Data);
            tail = tail.Prev;
        }
        return result.ToString();
    }
}
