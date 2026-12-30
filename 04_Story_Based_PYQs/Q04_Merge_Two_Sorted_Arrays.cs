using System;

// Input: m n, then m values of first sorted array and n of second.
class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int m = int.Parse(input[0]);
        int n = int.Parse(input[1]);
        if (m < 0 || n < 0)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int[] a = new int[m + n];
        int[] b = new int[n];
        int index = 2;

        for (int i = 0; i < m; i++)
        {
            a[i] = int.Parse(input[index++]);
            if (i > 0 && a[i] < a[i - 1])
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }
        }

        for (int i = 0; i < n; i++)
        {
            b[i] = int.Parse(input[index++]);
            if (i > 0 && b[i] < b[i - 1])
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }
        }

        int left = m - 1;
        int right = n - 1;
        int pos = m + n - 1;

        // Fill the first array from the back.
        while (right >= 0)
        {
            if (left >= 0 && a[left] > b[right])
                a[pos--] = a[left--];
            else
                a[pos--] = b[right--];
        }

        Console.WriteLine(string.Join(" ", a));
    }
}

// Time: O(m+n); extra algorithm space: O(1), excluding the arrays.
