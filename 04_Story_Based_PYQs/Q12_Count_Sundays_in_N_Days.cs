using System;

// Input: starting weekday, then N on the next line.
class Solution
{
    static void Main(string[] args)
    {
        string day = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
        string[] shortNames = { "sun", "mon", "tue", "wed", "thu", "fri", "sat" };
        string[] fullNames = { "sunday", "monday", "tuesday", "wednesday",
                               "thursday", "friday", "saturday" };

        int start = Array.IndexOf(shortNames, day);
        if (start == -1)
            start = Array.IndexOf(fullNames, day);

        if (!int.TryParse(Console.ReadLine(), out int n) || n < 0 || start == -1)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        // Include day 0 and day N, matching the Blackbook sample.
        int firstSunday = (7 - start) % 7;
        int count = 0;

        if (firstSunday <= n)
            count = 1 + (n - firstSunday) / 7;

        Console.WriteLine(count);
    }
}

// Time and space: O(1).
