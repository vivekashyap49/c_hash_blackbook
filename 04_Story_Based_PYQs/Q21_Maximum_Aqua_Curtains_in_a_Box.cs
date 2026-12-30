using System;

// Input: a/b string and positive box size on next line.
class Solution
{
    static void Main(string[] args)
    {
        string s = Console.ReadLine() ?? "";

        if (!int.TryParse(Console.ReadLine(), out int size) || size <= 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int count = 0;
        int max = 0;

        for (int i = 0; i < s.Length; i++)
        {
            if (s[i] == 'a')
                count++;
            else if (s[i] != 'b')
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            max = Math.Max(max, count);

            // Reset at the end of each box.
            if ((i + 1) % size == 0)
                count = 0;
        }

        Console.WriteLine(max);
    }
}

// Time: O(n); extra space: O(1).
