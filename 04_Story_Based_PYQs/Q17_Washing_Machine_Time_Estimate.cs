using System;

// Input: weight in grams. Invalid input and overload have separate outputs.
class Solution
{
    static void Main(string[] args)
    {
        if (!int.TryParse(Console.ReadLine(), out int weight) || weight < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        if (weight > 7000)
        {
            Console.WriteLine("OVERLOADED");
            return;
        }

        int time;
        if (weight == 0)
            time = 0;
        else if (weight <= 2000)
            time = 25;
        else if (weight <= 4000)
            time = 35;
        else
            time = 45;

        Console.WriteLine("Time Estimated: " + time + " minutes");
    }
}

// Time and space: O(1).
