// Q20 - Find the Kth Node From the End
// Input: n, followed by n integers, then k (1-based from the end).
// Output: Value of the kth node from the end, or INVALID POSITION.
//
// Example: list = 10 20 30 40 50, k = 2 -> output 40.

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
        int n;
        if (!ReadInt(out n) || n < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        Node head = null;
        Node tail = null;

        for (int i = 0; i < n; i++)
        {
            int value;
            if (!ReadInt(out value))
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            Node node = new Node(value);
            if (head == null) head = node;
            else tail.Next = node;
            tail = node;
        }

        int k;
        if (!ReadInt(out k))
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        if (k < 1)
        {
            Console.WriteLine("INVALID POSITION");
            return;
        }

        Node fast = head;

        // Move fast k nodes ahead.
        for (int i = 0; i < k; i++)
        {
            if (fast == null)
            {
                Console.WriteLine("INVALID POSITION");
                return;
            }

            fast = fast.Next;
        }

        Node slow = head;

        // Keep the pointers k nodes apart.
        while (fast != null)
        {
            fast = fast.Next;
            slow = slow.Next;
        }

        Console.WriteLine(slow.Data);

        // Time Complexity: O(n)
        // Extra Space: O(1) for the two pointers.
    }
}
