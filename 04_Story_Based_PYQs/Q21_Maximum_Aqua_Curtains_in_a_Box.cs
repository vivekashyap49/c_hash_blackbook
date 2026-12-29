// Q21 - Maximum Number of Aqua Curtains in One Box
// Input:
// First line: string containing only 'a' and 'b'.
// Second line: positive integer L (box size).
// Output: Maximum number of 'a' characters in any box.
//
// The last box may contain fewer than L characters and must also be checked.

using System;

class Program
{
    static void Main()
    {
        string curtains = Console.ReadLine();
        string lengthLine = Console.ReadLine();

        if (curtains == null || lengthLine == null)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int boxSize;

        if (!int.TryParse(lengthLine, out boxSize) || boxSize <= 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        for (int i = 0; i < curtains.Length; i++)
        {
            if (curtains[i] != 'a' && curtains[i] != 'b')
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }
        }

        int maximumA = 0;

        // Process each box separately. The final partial box is included.
        for (int start = 0; start < curtains.Length; start += boxSize)
        {
            int countA = 0;
            int end = Math.Min(start + boxSize, curtains.Length);

            for (int i = start; i < end; i++)
            {
                if (curtains[i] == 'a')
                    countA++;
            }

            if (countA > maximumA)
                maximumA = countA;
        }

        Console.WriteLine(maximumA);

        // Time Complexity: O(n)
        // Extra Space: O(1)
    }
}
