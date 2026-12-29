// Q13 - Find the Intersection of Two Singly Linked Lists
// Input:
// a = number of nodes unique to list A
// b = number of nodes unique to list B
// c = number of nodes in the shared tail
// Then enter a values for A's unique prefix, b values for B's unique prefix,
// and c values for the shared tail.
// Output: Value at the intersection node, or NO INTERSECTION.
//
// IMPORTANT: Intersection means both lists point to the SAME NODE object.
// Equal values alone do not mean that two lists intersect.

using System;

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
        int a, b, c;

        if (!ReadInt(out a) || !ReadInt(out b) || !ReadInt(out c) ||
            a < 0 || b < 0 || c < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int[] prefixA = new int[a];
        int[] prefixB = new int[b];
        int[] sharedValues = new int[c];

        for (int i = 0; i < a; i++)
            if (!ReadInt(out prefixA[i])) { Console.WriteLine("INVALID INPUT"); return; }

        for (int i = 0; i < b; i++)
            if (!ReadInt(out prefixB[i])) { Console.WriteLine("INVALID INPUT"); return; }

        for (int i = 0; i < c; i++)
            if (!ReadInt(out sharedValues[i])) { Console.WriteLine("INVALID INPUT"); return; }

        Node sharedTail = BuildList(sharedValues);
        Node headA = BuildPrefix(prefixA, sharedTail);
        Node headB = BuildPrefix(prefixB, sharedTail);

        Node intersection = GetIntersectionNode(headA, headB);

        if (intersection == null)
            Console.WriteLine("NO INTERSECTION");
        else
            Console.WriteLine(intersection.Data);

        // Time Complexity: O(a + b + c)
        // Extra Space: O(a + b + c) to construct the two lists and shared tail.
    }

    static Node BuildList(int[] values)
    {
        Node head = null;
        Node tail = null;

        for (int i = 0; i < values.Length; i++)
        {
            Node node = new Node(values[i]);
            if (head == null) head = node;
            else tail.Next = node;
            tail = node;
        }

        return head;
    }

    static Node BuildPrefix(int[] values, Node sharedTail)
    {
        Node head = null;
        Node tail = null;

        for (int i = 0; i < values.Length; i++)
        {
            Node node = new Node(values[i]);
            if (head == null) head = node;
            else tail.Next = node;
            tail = node;
        }

        if (head == null)
            return sharedTail;

        tail.Next = sharedTail;
        return head;
    }

    static Node GetIntersectionNode(Node headA, Node headB)
    {
        Node first = headA;
        Node second = headB;

        while (first != second)
        {
            first = (first == null) ? headB : first.Next;
            second = (second == null) ? headA : second.Next;
        }

        return first;
    }
}
