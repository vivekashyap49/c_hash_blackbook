using System;

// Input: n followed by n integers. Check palindrome and restore links.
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
        int n = int.Parse(input[index++]);
        if (n < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        Node head = null;
        Node tail = null;

        // Create the linked list.
        for (int i = 0; i < n; i++)
        {
            int value = int.Parse(input[index++]);
            Node node = new Node(value);

            if (head == null)
                head = node;
            else
                tail.Next = node;

            tail = node;
        }

        if (head == null || head.Next == null)
        {
            Console.WriteLine("true");
            return;
        }

        Node slow = head;
        Node fast = head;

        // Find the end of the first half.
        while (fast.Next != null && fast.Next.Next != null)
        {
            slow = slow.Next;
            fast = fast.Next.Next;
        }

        Node second = Reverse(slow.Next);
        Node a = head;
        Node b = second;
        bool palindrome = true;

        while (b != null)
        {
            if (a.Data != b.Data)
            {
                palindrome = false;
                break;
            }

            a = a.Next;
            b = b.Next;
        }

        // Restore the list after comparing both halves.
        slow.Next = Reverse(second);
        Console.WriteLine(palindrome ? "true" : "false");
    }

    static Node Reverse(Node head)
    {
        Node prev = null;
        Node curr = head;

        while (curr != null)
        {
            Node next = curr.Next;
            curr.Next = prev;
            prev = curr;
            curr = next;
        }

        return prev;
    }
}

// Time: O(n); extra algorithm space: O(1).
