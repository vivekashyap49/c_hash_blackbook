using System;

// Find the largest odd-number substring without leading zeroes.
class Solution
{
    static void Main(string[] args)
    {
        string s = Console.ReadLine() ?? "";

        foreach (char ch in s)
        {
            if (ch < '0' || ch > '9')
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }
        }

        int right = s.Length - 1;

        // Remove even digits from the end.
        while (right >= 0 && (s[right] - '0') % 2 == 0)
            right--;

        int left = 0;

        while (left <= right && s[left] == '0')
            left++;

        Console.WriteLine(s.Substring(left, right - left + 1));
    }
}

// Time: O(n); space: O(n) for the output.
