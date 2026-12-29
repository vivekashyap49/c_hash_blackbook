// Q12 - Remove Duplicates From a Sorted Doubly Linked List
// Input: n, followed by n values in non-decreasing order.
// Output: Updated list with each distinct value appearing once.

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
        int previousValue = 0;

        for (int i = 0; i < n; i++)
        {
            int value;
            if (!ReadInt(out value)) { Console.WriteLine("INVALID INPUT"); return; }

            if (i > 0 && value < previousValue)
            {
                Console.WriteLine("INPUT MUST BE SORTED");
                return;
            }

            Node node = new Node(value);
            node.Prev = tail;
            if (head == null) head = node;
            else tail.Next = node;
            tail = node;

            previousValue = value;
        }

        Node current = head;

        while (current != null && current.Next != null)
        {
            if (current.Data == current.Next.Data)
            {
                Node duplicate = current.Next;
                current.Next = duplicate.Next;

                if (duplicate.Next != null)
                    duplicate.Next.Prev = current;
            }
            else
            {
                current = current.Next;
            }
        }

        PrintList(head);

        // Time Complexity: O(n)
        // Extra Space: O(n) for the input list; duplicate removal uses O(1).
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
