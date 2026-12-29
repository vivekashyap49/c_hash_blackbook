using System;

class Program
{
    // Q4. Check whether an integer reads the same forward and backward.
    // Input: one integer n. Output: true or false.
    static void Main()
    {
        string? input = Console.ReadLine();

        if (!long.TryParse(input, out long n))
        {
            Console.WriteLine("Invalid input");
            return;
        }

        if (n < 0)
        {
            Console.WriteLine("false");
            return;
        }

        string number = n.ToString();
        int left = 0;
        int right = number.Length - 1;
        bool isPalindrome = true;

        while (left < right)
        {
            if (number[left] != number[right])
            {
                isPalindrome = false;
                break;
            }

            left++;
            right--;
        }

        Console.WriteLine(isPalindrome ? "true" : "false");
    }
}

// Time: O(d), where d is the number of digits.
// Space: O(d) for the string representation.
