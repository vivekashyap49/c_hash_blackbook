using System;

// Input: n, n nonnegative heights.
class Solution
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);

        if (input.Length == 0 || !int.TryParse(input[0], out int n) ||
            n < 0 || input.Length - 1 < n)
        {
            Console.WriteLine("INVALID INPUT");
            return;
        }

        int[] arr = new int[n];

        for (int i = 0; i < n; i++)
        {
            if (!int.TryParse(input[i + 1], out arr[i]) || arr[i] < 0)
            {
                Console.WriteLine("INVALID INPUT");
                return;
            }
        }

        int left = 0;
        int right = n - 1;
        int leftMax = 0;
        int rightMax = 0;
        long water = 0;

        // Process the side with the smaller height.
        while (left < right)
        {
            if (arr[left] <= arr[right])
            {
                leftMax = Math.Max(leftMax, arr[left]);
                water += leftMax - arr[left];
                left++;
            }
            else
            {
                rightMax = Math.Max(rightMax, arr[right]);
                water += rightMax - arr[right];
                right--;
            }
        }

        Console.WriteLine(water);
    }
}

// Time: O(n); extra algorithm space: O(1), excluding input.
