// Q01 - Count the Difference Between '*' and '#'
// Input: One string containing only '*' and '#'.
// Output: count('*') - count('#').
// Positive means more stars, negative means more hashes.

using System;

class Program
{
    static void Main()
    {
        string input = Console.ReadLine();

        if (input == null)
            input = "";

        int starCount = 0;
        int hashCount = 0;

        for (int i = 0; i < input.Length; i++)
        {
            if (input[i] == '*')
                starCount++;
            else if (input[i] == '#')
                hashCount++;
            else
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }
        }

        Console.WriteLine(starCount - hashCount);

        // Time Complexity: O(n)
        // Extra Space: O(1)
    }
}
