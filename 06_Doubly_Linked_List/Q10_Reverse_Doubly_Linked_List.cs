// Q10 - Reverse a Doubly Linked List In Place
// Input: n, followed by n node values.
// Output: Reversed list.
//
// At each node, swap the roles of Prev and Next.
// Move using the original Next reference saved before swapping.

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

        head = Reverse(head);
        PrintList(head);

        // Time Complexity: O(n)
        // Extra Space: O(1) for reversal; O(n) for the input list.
    }

    static Node Reverse(Node head)
    {
        Node current = head;
        Node newHead = null;

        while (current != null)
        {
            Node originalNext = current.Next;

            current.Next = current.Prev;
            current.Prev = originalNext;

            newHead = current;
            current = originalNext;
        }

        return newHead;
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
