// Q12 - Count Sundays in N Days
// Input:
// First line: starting day (sun, mon, tue, wed, thu, fri or sat).
// Second line: number of days.
// Output: Number of Sundays in those N days.

using System;

class Program
{
    static void Main()
    {
        string startDay = Console.ReadLine();
        string daysLine = Console.ReadLine();

        if (startDay == null || daysLine == null)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        startDay = startDay.Trim().ToLowerInvariant();

        string[] shortDayNames = {
            "sun", "mon", "tue", "wed", "thu", "fri", "sat"
        };

        string[] fullDayNames = {
            "sunday", "monday", "tuesday", "wednesday",
            "thursday", "friday", "saturday"
        };

        int startingIndex = -1;

        for (int i = 0; i < shortDayNames.Length; i++)
        {
            if (startDay == shortDayNames[i] || startDay == fullDayNames[i])
            {
                startingIndex = i;
                break;
            }
        }

        int numberOfDays;

        if (startingIndex == -1 ||
            !int.TryParse(daysLine, out numberOfDays) ||
            numberOfDays < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        // Find how many days we must move forward to reach the first Sunday.
        int daysUntilSunday = (7 - startingIndex) % 7;
        int sundayCount = 0;

        if (daysUntilSunday < numberOfDays)
        {
            sundayCount = 1 + (numberOfDays - 1 - daysUntilSunday) / 7;
        }

        Console.WriteLine(sundayCount);

        // Time Complexity: O(1)
        // Extra Space: O(1)
    }
}
