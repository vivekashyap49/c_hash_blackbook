using System;

// Input: n followed by n values (0, 1 or 2).
class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int n = int.Parse(input[0]);
        if (n < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int[] a = new int[n];

        for (int i = 0; i < n; i++)
        {
            a[i] = int.Parse(input[i + 1]);

            if (a[i] < 0 || a[i] > 2)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }
        }

        int low = 0;
        int mid = 0;
        int high = n - 1;

        // Dutch national flag: zeros left, ones middle, twos right.
        while (mid <= high)
        {
            if (a[mid] == 0)
            {
                int temp = a[low];
                a[low] = a[mid];
                a[mid] = temp;
                low++;
                mid++;
            }
            else if (a[mid] == 1)
                mid++;
            else
            {
                int temp = a[high];
                a[high] = a[mid];
                a[mid] = temp;
                high--;
            }
        }

        Console.WriteLine(string.Join(" ", a));
    }
}

// Time: O(n); extra algorithm space: O(1).
