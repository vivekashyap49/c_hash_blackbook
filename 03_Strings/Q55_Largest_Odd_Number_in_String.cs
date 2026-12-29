// Q55 - Largest Odd Number in a String
// Input: One line containing a non-negative integer as a string.
// Output: The largest-valued odd-number substring without leading zeroes.
//
// Do not convert the complete string to int or long.
// The number can be much larger than the range of built-in integer types.

using System;

class Program
{
    static void Main()
    {
        string number = Console.ReadLine();

        if (number == null)
            number = "";

        // Check that the input contains only decimal digits.
        for (int i = 0; i < number.Length; i++)
        {
            if (number[i] < '0' || number[i] > '9')
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }
        }

        int lastOddIndex = -1;

        // The largest possible odd substring ends at the last odd digit.
        for (int i = number.Length - 1; i >= 0; i--)
        {
            int digit = number[i] - '0';

            if (digit % 2 != 0)
            {
                lastOddIndex = i;
                break;
            }
        }

        if (lastOddIndex == -1)
        {
            // No odd digit means no odd-number substring exists.
            Console.WriteLine("");
            return;
        }

        // Take the longest prefix that ends at the last odd digit.
        string answer = number.Substring(0, lastOddIndex + 1);

        // Remove leading zeroes without converting the number to an integer.
        int firstNonZeroIndex = 0;

        while (firstNonZeroIndex < answer.Length &&
               answer[firstNonZeroIndex] == '0')
        {
            firstNonZeroIndex++;
        }

        answer = answer.Substring(firstNonZeroIndex);
        Console.WriteLine(answer);

        // Time Complexity: O(n)
        // Extra Space: O(n) for the resulting substring.
    }
}
