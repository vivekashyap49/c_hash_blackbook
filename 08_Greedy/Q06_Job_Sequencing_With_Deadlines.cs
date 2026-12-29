// Q06 - Job Sequencing with Deadlines (Additional Greedy Practice)
// Each job takes one unit of time.
// A job earns its profit only when completed on or before its deadline.
// Select jobs to maximize total profit.
//
// Input:
// n
// deadline1 profit1
// deadline2 profit2
// ...
//
// Output:
// Number of selected jobs and maximum total profit.
//
// Example:
// Input:
// 4
// 4 20
// 1 10
// 1 40
// 1 30
// Output:
// 2 60

using System;

class Job
{
    public int Id;
    public int Deadline;
    public int Profit;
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

        Job[] jobs = new Job[n];
        int maximumDeadline = 0;

        for (int i = 0; i < n; i++)
        {
            int deadline, profit;

            if (!int.TryParse(input[index++], out deadline) ||
                !int.TryParse(input[index++], out profit) ||
                deadline < 0 || profit < 0)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }

            jobs[i] = new Job();
            jobs[i].Id = i + 1;
            jobs[i].Deadline = deadline;
            jobs[i].Profit = profit;

            if (deadline > maximumDeadline)
                maximumDeadline = deadline;
        }

        // Sort jobs by profit, from highest to lowest.
        Array.Sort(jobs, delegate(Job a, Job b)
        {
            return b.Profit.CompareTo(a.Profit);
        });

        // At most n jobs can be completed, so more than n time slots
        // are never needed even if a deadline is very large.
        int availableSlots = Math.Min(maximumDeadline, n);
        bool[] slotUsed = new bool[availableSlots + 1];

        int jobsDone = 0;
        long totalProfit = 0;

        foreach (Job job in jobs)
        {
            // Place each job in the latest free slot before its deadline.
            int lastPossibleSlot = Math.Min(job.Deadline, availableSlots);

            for (int slot = lastPossibleSlot; slot >= 1; slot--)
            {
                if (!slotUsed[slot])
                {
                    slotUsed[slot] = true;
                    jobsDone++;
                    totalProfit += job.Profit;
                    break;
                }
            }
        }

        Console.WriteLine(jobsDone + " " + totalProfit);

        // Time Complexity: O(n log n + n * min(maxDeadline, n)).
        // Extra Space: O(n) for jobs and the time-slot array.
    }
}
