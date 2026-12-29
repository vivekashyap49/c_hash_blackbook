// Q12 - Check Whether a Linked List Is a Palindrome
// Input: n, followed by n integers.
// Output: true or false.
//
// The second half is reversed for comparison and then restored.
// Therefore, the original linked list structure remains unchanged.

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

        Console.WriteLine(IsPalindrome(head) ? "true" : "false");

        // Time Complexity: O(n)
        // Extra Space: O(1), excluding the linked list itself.
    }

    static bool IsPalindrome(Node head)
    {
        if (head == null || head.Next == null)
            return true;

        Node slow = head;
        Node fast = head;
        Node previousSlow = null;

        while (fast != null && fast.Next != null)
        {
            previousSlow = slow;
            slow = slow.Next;
            fast = fast.Next.Next;
        }

        Node middle = null;
        Node secondHalfStart;

        if (fast != null)
        {
            // Odd number of nodes: skip the exact middle node.
            middle = slow;
            secondHalfStart = slow.Next;
        }
        else
        {
            // Even number of nodes: slow is the first node of the second half.
            secondHalfStart = slow;
        }

        Node reversedSecondHalf = Reverse(secondHalfStart);
        Node left = head;
        Node right = reversedSecondHalf;
        bool isPalindrome = true;

        while (right != null)
        {
            if (left.Data != right.Data)
            {
                isPalindrome = false;
                break;
            }

            left = left.Next;
            right = right.Next;
        }

        // Restore the second half so this check does not mutate the input list.
        Node restoredSecondHalf = Reverse(reversedSecondHalf);

        if (middle != null)
            middle.Next = restoredSecondHalf;
        else
            previousSlow.Next = restoredSecondHalf;

        return isPalindrome;
    }

    static Node Reverse(Node head)
    {
        Node previous = null;
        Node current = head;

        while (current != null)
        {
            Node nextNode = current.Next;
            current.Next = previous;
            previous = current;
            current = nextNode;
        }

        return previous;
    }
}
