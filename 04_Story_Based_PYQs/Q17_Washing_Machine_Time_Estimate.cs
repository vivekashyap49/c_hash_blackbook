// Q17 - Washing Machine Time Estimate
// Input: One integer weight in grams.
// Output:
// 0       -> Time Estimated: 0 minutes
// 1-2000  -> Time Estimated: 25 minutes
// 2001-4000 -> Time Estimated: 35 minutes
// 4001-7000 -> Time Estimated: 45 minutes
// Above 7000 -> OVERLOADED
// Negative or non-integer input -> INVALID INPUT

using System;

class Program
{
    static void Main()
    {
        int weight;

        if (!int.TryParse(Console.ReadLine(), out weight) || weight < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        if (weight > 7000)
        {
            Console.WriteLine("OVERLOADED");
            return;
        }

        int minutes;

        if (weight == 0)
            minutes = 0;
        else if (weight <= 2000)
            minutes = 25;
        else if (weight <= 4000)
            minutes = 35;
        else
            minutes = 45;

        Console.WriteLine("Time Estimated: " + minutes + " minutes");

        // Time Complexity: O(1)
        // Extra Space: O(1)
    }
}
