using System;

// Check if the input string is a palindrome (case-sensitive).
class Solution
{
    static void Main(string[] args)
    {
        string s = Console.ReadLine() ?? "";
        bool palindrome = true;

        for (int i = 0; i < s.Length / 2; i++)
        {
            if (s[i] != s[s.Length - 1 - i])
            {
                palindrome = false;
                break;
            }
        }

        Console.WriteLine(palindrome ? "true" : "false");
    }
}

// Time: O(n); extra space: O(1).
