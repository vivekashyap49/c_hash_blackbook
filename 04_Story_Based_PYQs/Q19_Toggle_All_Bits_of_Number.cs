// Q19 - Toggle All Bits From the Most Significant Bit
// Input: One integer N (1 <= N <= 100).
// Output: Decimal value after toggling every bit in N's binary representation.
//
// Example: 10 is 1010 in binary.
// Toggling all four bits gives 0101, which is 5.

using System;

class Program
{
    static void Main()
    {
        int number;

        if (!int.TryParse(Console.ReadLine(), out number) ||
            number < 1 || number > 100)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        // Create a bit mask containing the same number of 1 bits as N has bits.
        int mask = 1;

        while (mask < number)
        {
            mask = (mask << 1) | 1;
        }

        // XOR with the all-ones mask toggles every bit in the number's width.
        int answer = number ^ mask;

        Console.WriteLine(answer);

        // Time Complexity: O(log N)
        // Extra Space: O(1)
    }
}
