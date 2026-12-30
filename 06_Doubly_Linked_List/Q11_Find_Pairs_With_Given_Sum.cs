using System;

// Input: n, n sorted values, then target. Print unique pairs or NO PAIR.
class Node
{
    public int Data;
    public Node Prev;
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
        int n = int.Parse(input[0]);

        if (n < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        Node head = null;
        Node tail = null;

        // Build the doubly linked list.
        for (int i = 0; i < n; i++)
        {
            int value = int.Parse(input[i + 1]);
            if (tail != null && value < tail.Data)
            {
                Console.WriteLine("INPUT MUST BE SORTED");
                return;
            }

            Node node = new Node(value);
            node.Prev = tail;

            if (head == null)
                head = node;
            else
                tail.Next = node;

            tail = node;
        }

        int target = int.Parse(input[n + 1]);
        Node left = head;
        Node right = tail;
        bool found = false;

        // Stop when pointers meet or cross, including across duplicate groups.
        while (left != null && right != null &&
               left != right && left != right.Next &&
               left.Data <= right.Data)
        {
            long sum = (long)left.Data + right.Data;

            if (sum == target)
            {
                int a = left.Data;
                int b = right.Data;
                Console.WriteLine(a + " " + b);
                found = true;

                while (left != null && left.Data == a)
                    left = left.Next;

                while (right != null && right.Data == b)
                    right = right.Prev;
            }
            else if (sum < target)
            {
                int a = left.Data;
                while (left != null && left.Data == a)
                    left = left.Next;
            }
            else
            {
                int b = right.Data;
                while (right != null && right.Data == b)
                    right = right.Prev;
            }
        }

        if (!found)
            Console.WriteLine("NO PAIR");
    }
}

// Time: O(n) including input/output; extra algorithm space: O(1).
