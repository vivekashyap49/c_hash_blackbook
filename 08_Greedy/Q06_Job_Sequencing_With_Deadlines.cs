using System;

// Input: n, then n deadline/profit pairs. Each job needs one slot.
class Job
{
    public int Deadline;
    public int Profit;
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

        Job[] jobs = new Job[n];
        int maxDeadline = 0;
        int index = 1;

        for (int i = 0; i < n; i++)
        {
            if (!int.TryParse(input[index++], out int deadline) ||
                !int.TryParse(input[index++], out int profit) ||
                deadline < 0 || profit < 0)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            jobs[i] = new Job();
            jobs[i].Deadline = deadline;
            jobs[i].Profit = profit;
            maxDeadline = Math.Max(maxDeadline, deadline);
        }

        // Try the most profitable job first.
        Array.Sort(jobs, (a, b) => b.Profit.CompareTo(a.Profit));

        int slots = Math.Min(maxDeadline, n);
        bool[] used = new bool[slots + 1];
        int count = 0;
        long total = 0;

        foreach (Job job in jobs)
        {
            // Choose the latest available slot before the deadline.
            for (int i = Math.Min(job.Deadline, slots); i >= 1; i--)
            {
                if (!used[i])
                {
                    used[i] = true;
                    count++;
                    total += job.Profit;
                    break;
                }
            }
        }

        Console.WriteLine(count + " " + total);
    }
}

// Time: O(n log n + n*min(maxDeadline,n)); space: O(n).
