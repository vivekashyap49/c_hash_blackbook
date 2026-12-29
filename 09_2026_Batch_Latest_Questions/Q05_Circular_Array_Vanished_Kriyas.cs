// Q05 - Circular Array: Vanished Kriyas
// Blackbook: 2026 Batch Latest Questions, Question 5.
//
// Kriyas are numbered from 1 to n in a circle.
// When kriya x is selected, its immediate left and right neighbours vanish.
//
// Input:
// n x
//
// Output: Number of distinct kriyas that vanish.
//
// Example:
// Input:
// 10 1
// Output:
// 2
//
// Boundary handling:
// n = 1 -> there are no other kriyas to vanish.
// n = 2 -> the left and right neighbour refer to the same other kriya,
//          so one distinct kriya vanishes.
// n >= 3 -> two distinct neighbours vanish.

using System;

class Program
{
    static void Main()
    {
        string[] input = Console.In.ReadToEnd().Split(
            new char[] { ' ', '\n', '\r', '\t' },
            StringSplitOptions.RemoveEmptyEntries);

        int n, x;

        if (input.Length < 2 ||
            !int.TryParse(input[0], out n) ||
            !int.TryParse(input[1], out x) ||
            n <= 0 || x < 1 || x > n)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int vanishedCount;

        if (n == 1)
        {
            vanishedCount = 0;
        }
        else if (n == 2)
        {
            vanishedCount = 1;
        }
        else
        {
            vanishedCount = 2;
        }

        Console.WriteLine(vanishedCount);

        // Time Complexity: O(1)
        // Extra Space: O(1)
    }
}
