// Q03 - Perfect-Square Digit Sum Number
// Blackbook: 2026 Batch Latest Questions, Question 3.
//
// Generate any n-digit positive number such that the sum of the squares
// of its digits is a perfect square.
//
// Simple construction:
// 1 followed by (n - 1) zeroes.
//
// Sum of digit squares = 1*1 + 0*0 + ... + 0*0 = 1.
// Since 1 is a perfect square, this construction is always valid.
//
// Input: Number of digits n.
// Output: Any valid n-digit number.
//
// Example:
// Input:
// 3
// Output:
// 100

using System;
using System.Text;

class Program
{
    static void Main()
    {
        int n;

        if (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        StringBuilder number = new StringBuilder();

        // The first digit must be non-zero so that the number has n digits.
        number.Append('1');

        // All remaining digits are zero.
        for (int i = 1; i < n; i++)
            number.Append('0');

        Console.WriteLine(number.ToString());

        // Digit-square sum is always 1, which is a perfect square.
        // Time Complexity: O(n)
        // Extra Space: O(n) for the generated number.
    }
}
