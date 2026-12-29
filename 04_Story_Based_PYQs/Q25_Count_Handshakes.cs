// Q25 - Count Handshakes in a Meeting
// Input:
// T (number of test cases)
// T lines/tokens containing the number of people N.
// Output: Number of unique handshakes for each test case.
//
// Every pair of different people shakes hands exactly once.
// Formula: N * (N - 1) / 2

using System;

class Program
{
    static void Main()
    {
        int testCases;

        if (!int.TryParse(Console.ReadLine(), out testCases) || testCases < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        for (int i = 0; i < testCases; i++)
        {
            long people;

            if (!long.TryParse(Console.ReadLine(), out people) ||
                people <= 0 || people >= 1000000)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            long handshakes = people * (people - 1) / 2;
            Console.WriteLine(handshakes);
        }

        // Time Complexity: O(T)
        // Extra Space: O(1)
    }
}
