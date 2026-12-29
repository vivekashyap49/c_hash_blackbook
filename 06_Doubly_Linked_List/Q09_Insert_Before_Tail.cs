// Q09 - Insert a New Node Before the Current Tail
// Input: n, n node values, then the new value.
// If the list is empty, there is no tail, so print INVALID POSITION.
// Output: Updated list.
//
// For a one-node list, the new node becomes the head and the old node remains tail.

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

        int newValue;
        if (!ReadInt(out newValue)) { Console.WriteLine("INVALID INPUT"); return; }

        if (tail == null)
        {
            Console.WriteLine("INVALID POSITION");
            return;
        }

        Node newNode = new Node(newValue);
        Node previousTail = tail.Prev;

        newNode.Prev = previousTail;
        newNode.Next = tail;
        tail.Prev = newNode;

        if (previousTail != null)
            previousTail.Next = newNode;
        else
            head = newNode;

        PrintList(head);

        // Time Complexity: O(n) to build the list; insertion itself is O(1)
        // because the tail reference is maintained.
        // Extra Space: O(n) for the input list plus one new node.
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
