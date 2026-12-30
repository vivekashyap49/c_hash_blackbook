// Q47 - Maximum Product Subarray
// Input: n, followed by n integers.
// Prints only the answer for online-judge compatibility.

using System;
using System.Numerics;

class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int inputIndex = 0;

        int n = int.Parse(input[inputIndex++]);
        if (n <= 0) { Console.WriteLine(0); return; }

        int[] numbers = new int[n];
        for (int readIndex = 0; readIndex < numbers.Length; readIndex++)
            numbers[readIndex] = int.Parse(input[inputIndex++]);
        BigInteger maximumEndingHere = numbers[0];
        BigInteger minimumEndingHere = numbers[0];
        BigInteger answer = numbers[0];

        for (int i = 1; i < n; i++)
        {
            BigInteger value = numbers[i];

            // A negative number swaps the roles of maximum and minimum products.
            if (value < 0)
            {
                BigInteger temporary = maximumEndingHere;
                maximumEndingHere = minimumEndingHere;
                minimumEndingHere = temporary;
            }

            BigInteger productWithMaximum = maximumEndingHere * value;
            BigInteger productWithMinimum = minimumEndingHere * value;

            maximumEndingHere = BigInteger.Max(value, productWithMaximum);
            minimumEndingHere = BigInteger.Min(value, productWithMinimum);

            if (maximumEndingHere > answer)
                answer = maximumEndingHere;
        }

        // O(n) arithmetic operations. BigInteger prevents product overflow.
        // Extra memory depends on the number of digits in the products.
        Console.WriteLine(answer);
    }
}
