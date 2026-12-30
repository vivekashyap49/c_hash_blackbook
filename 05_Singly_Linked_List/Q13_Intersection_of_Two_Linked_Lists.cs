using System;

// Input: a b c, then a unique A values, b unique B values, c shared values.
class Node
{
    public int Data;
    public Node Next;

    public Node(int data)
    {
        Data = data;
    }
}

class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int index = 0;
        int a = int.Parse(input[index++]);
        int b = int.Parse(input[index++]);
        int c = int.Parse(input[index++]);

        if (a < 0 || b < 0 || c < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        // Build the same shared nodes once, not two copies.
        Node shared = BuildList(input, index + a + b, c, null);
        Node headA = BuildList(input, index, a, shared);
        Node headB = BuildList(input, index + a, b, shared);

        Node first = headA;
        Node second = headB;

        // Switch lists when a pointer reaches the end.
        while (first != second)
        {
            first = first == null ? headB : first.Next;
            second = second == null ? headA : second.Next;
        }

        if (first == null)
            Console.WriteLine("NO INTERSECTION");
        else
            Console.WriteLine(first.Data);
    }

    static Node BuildList(string[] input, int start, int count, Node suffix)
    {
        Node head = suffix;

        // Build backwards so the last new node points to the shared suffix.
        for (int i = start + count - 1; i >= start; i--)
        {
            Node node = new Node(int.Parse(input[i]));
            node.Next = head;
            head = node;
        }

        return head;
    }
}

// Time: O(a+b+c); extra intersection-search space: O(1).
