// Q15 - Find the Starting Node of a Cycle
// Input: n, n node values, then cycleIndex.
// cycleIndex is 0-based; -1 means there is no cycle.
// Output: 0-based index of the cycle's starting node, or NO CYCLE.
//
// Floyd's algorithm finds the meeting point. Resetting one pointer to head
// and moving both pointers one step at a time finds the cycle entry.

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

        Node[] nodes = new Node[n];

        for (int i = 0; i < n; i++)
        {
            int value;
            if (!ReadInt(out value))
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            nodes[i] = new Node(value);
            if (i > 0)
                nodes[i - 1].Next = nodes[i];
        }

        int cycleIndex;
        if (!ReadInt(out cycleIndex) ||
            cycleIndex < -1 || cycleIndex >= n)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        if (n > 0 && cycleIndex >= 0)
            nodes[n - 1].Next = nodes[cycleIndex];

        Node entry = FindCycleStart(n == 0 ? null : nodes[0]);

        if (entry == null)
        {
            Console.WriteLine("NO CYCLE");
            return;
        }

        int answerIndex = 0;
        Node current = nodes[0];

        while (current != entry)
        {
            current = current.Next;
            answerIndex++;
        }

        Console.WriteLine(answerIndex);

        // Time Complexity: O(n)
        // Extra Space: O(n) to construct the test list; algorithm uses O(1).
    }

    static Node FindCycleStart(Node head)
    {
        Node slow = head;
        Node fast = head;

        while (fast != null && fast.Next != null)
        {
            slow = slow.Next;
            fast = fast.Next.Next;

            if (slow == fast)
            {
                slow = head;

                while (slow != fast)
                {
                    slow = slow.Next;
                    fast = fast.Next;
                }

                return slow;
            }
        }

        return null;
    }
}
