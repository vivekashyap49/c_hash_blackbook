using System;

// Input: n, then n start/finish pairs. Select the most non-overlapping activities.
class Activity
{
    public int Start;
    public int Finish;
}

class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);

        if (input.Length == 0 || !int.TryParse(input[0], out int n) ||
            n < 0 || input.Length - 1 < 2L * n)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        Activity[] arr = new Activity[n];
        int index = 1;

        for (int i = 0; i < n; i++)
        {
            if (!int.TryParse(input[index++], out int start) ||
                !int.TryParse(input[index++], out int finish) || finish < start)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            arr[i] = new Activity();
            arr[i].Start = start;
            arr[i].Finish = finish;
        }

        // Sort by finish time; break ties by start time.
        Array.Sort(arr, (a, b) =>
        {
            if (a.Finish == b.Finish)
                return a.Start.CompareTo(b.Start);

            return a.Finish.CompareTo(b.Finish);
        });

        int count = 0;
        int lastFinish = int.MinValue;

        foreach (Activity a in arr)
        {
            if (a.Start >= lastFinish)
            {
                count++;
                lastFinish = a.Finish;
            }
        }

        Console.WriteLine(count);
    }
}

// Time: O(n log n); space: O(n).
