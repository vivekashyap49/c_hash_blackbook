// Q04 - Activity Selection (Additional Greedy Practice)
// Select the maximum number of non-overlapping activities.
//
// Input:
// n
// start1 finish1
// start2 finish2
// ...
//
// An activity can be selected when its start time is greater than
// or equal to the finish time of the previously selected activity.
//
// Output: Maximum number of activities that can be selected.
//
// Example:
// Input:
// 4
// 1 2
// 3 4
// 0 6
// 5 7
// Output:
// 3

using System;

class Activity
{
    public int Start;
    public int Finish;
}

class Program
{
    static void Main()
    {
        string[] input = Console.In.ReadToEnd().Split(
            new char[] { ' ', '\n', '\r', '\t' },
            StringSplitOptions.RemoveEmptyEntries);

        int index = 0;
        int n;

        if (input.Length == 0 ||
            !int.TryParse(input[index++], out n) ||
            n < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        if (input.Length - index < 2 * n)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        Activity[] activities = new Activity[n];

        for (int i = 0; i < n; i++)
        {
            int start, finish;

            if (!int.TryParse(input[index++], out start) ||
                !int.TryParse(input[index++], out finish) ||
                finish < start)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            activities[i] = new Activity();
            activities[i].Start = start;
            activities[i].Finish = finish;
        }

        // Sort activities by finishing time.
        Array.Sort(activities, delegate(Activity a, Activity b)
        {
            int result = a.Finish.CompareTo(b.Finish);

            if (result == 0)
                result = a.Start.CompareTo(b.Start);

            return result;
        });

        int selectedCount = 0;
        int lastFinishTime = int.MinValue;

        foreach (Activity activity in activities)
        {
            if (selectedCount == 0 || activity.Start >= lastFinishTime)
            {
                selectedCount++;
                lastFinishTime = activity.Finish;
            }
        }

        Console.WriteLine(selectedCount);

        // Time Complexity: O(n log n) for sorting.
        // Extra Space: O(n) for storing the activities.
    }
}
