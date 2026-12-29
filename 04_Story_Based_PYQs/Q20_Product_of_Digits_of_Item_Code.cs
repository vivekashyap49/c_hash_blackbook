// Q20 - Product of Digits of an Item Code
// Input: A non-negative integer written as a string.
// Output: Product of all its digits.
//
// BigInteger is used so the product does not overflow for long input values.

using System;
using System.Numerics;

class Program
{
    static void Main()
    {
        string number = Console.ReadLine();

        if (number == null || number.Length == 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        BigInteger product = BigInteger.One;

        for (int i = 0; i < number.Length; i++)
        {
            if (number[i] < '0' || number[i] > '9')
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            int digit = number[i] - '0';
            product = product * digit;
        }

        Console.WriteLine(product);

        // Time Complexity: O(d), where d is the number of digits.
        // Extra Space: Depends on the size of the BigInteger result.
    }
}
