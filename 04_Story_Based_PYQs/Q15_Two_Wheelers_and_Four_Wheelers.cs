// Q15 - Calculate Two-Wheelers and Four-Wheelers
// Input:
// First line: total vehicles V.
// Second line: total wheels W.
// Output: TW = number of two-wheelers, FW = number of four-wheelers.
//
// Equations:
// TW + FW = V
// 2 * TW + 4 * FW = W

using System;

class Program
{
    static void Main()
    {
        long vehicles, wheels;

        if (!long.TryParse(Console.ReadLine(), out vehicles) ||
            !long.TryParse(Console.ReadLine(), out wheels) ||
            vehicles <= 0 || wheels < 2 || wheels % 2 != 0 ||
            vehicles >= wheels)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        // Each vehicle needs at least 2 wheels and at most 4 wheels.
        if (wheels < 2 * vehicles || wheels > 4 * vehicles)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        long fourWheelers = (wheels - 2 * vehicles) / 2;
        long twoWheelers = vehicles - fourWheelers;

        if (twoWheelers < 0 || fourWheelers < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        Console.WriteLine("TW =" + twoWheelers + " FW=" + fourWheelers);

        // Time Complexity: O(1)
        // Extra Space: O(1)
    }
}
