// Q01 - Count the Difference Between '*' and '#'
// Input: One string containing only '*' and '#'.
// Output: count('*') - count('#').
// Positive means more stars, negative means more hashes.

using System;

class Solution
{
    static void Main(string[] args)
    {
        string input = Console.ReadLine() ?? "";

        int count = 0;

        for (int i = 0; i < input.Length; i++)
        {
            if (input[i] == '*')
                count++;
            else if (input[i] == '#')
                count--;
            else
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }
        }

        Console.WriteLine(count);

        // Time Complexity: O(n)
        // Extra Space: O(1)
    }
}
