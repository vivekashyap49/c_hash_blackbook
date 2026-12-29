// Q54 - Palindrome Check
// Input: One line containing the string.
// Output: true if it is a palindrome; otherwise false.
//
// This solution checks the string exactly as given.
// It is case-sensitive and does not remove spaces or punctuation.

using System;

class Program
{
    static void Main()
    {
        string input = Console.ReadLine();

        if (input == null)
            input = "";

        int left = 0;
        int right = input.Length - 1;
        bool isPalindrome = true;

        // Compare the first and last characters, moving towards the centre.
        while (left < right)
        {
            if (input[left] != input[right])
            {
                isPalindrome = false;
                break;
            }

            left++;
            right--;
        }

        Console.WriteLine(isPalindrome ? "true" : "false");

        // Time Complexity: O(n)
        // Extra Space: O(1)
    }
}
